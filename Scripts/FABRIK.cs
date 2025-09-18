using System.Collections.Generic;
using UnityEngine;

public class FABRIK : MonoBehaviour
{
    public Transform[] joints; // 관절 배열
    public Transform target;   // 목표 위치
    public float tolerance = 0.001f; // 목표 위치에 도달하는 허용 오차
    public int maxIterations = 15; // 최대 반복 횟수

    private List<float> boneLengths = new List<float>(); // 각 뼈대의 길이
    private Vector3[] jointPositions;
    private float totalLength;

    void Start()
    {
        // 뼈대 길이 저장
        jointPositions = new Vector3[joints.Length];
        for (int i = 0; i < joints.Length-1; i++)
        {
            float length = Vector3.Distance(joints[i].position, joints[i + 1].position);
            boneLengths.Add(length);
            totalLength += length;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // 목표가 도달할 수 없는 경우, 직선으로 뻗음
        if (Vector3.Distance(joints[0].position, target.position) > totalLength)
        {
            Vector3 dir = (target.position - joints[0].position).normalized;
            for (int i = 0; i < joints.Length - 1; i++)
            {
                jointPositions[i + 1] = jointPositions[i] + dir * boneLengths[i];
            }
        }
        else // 목표가 체인 길이 내에 있으면 FABRIK 실행
        {
            //현재 관절 위치를 배열에 저장
            for (int i = 0; i < joints.Length; i++)
            {
                jointPositions[i] = joints[i].position;
            }

            for (int iteration = 0; iteration < maxIterations; iteration++)
            {
                // 1. 역방향 단계
                jointPositions[jointPositions.Length - 1] = target.position;//end 지점을 target position으로 이동
                for (int i = jointPositions.Length - 2; i >= 0; i--)
                {
                    //선형보간(Lerp) 사용
                    float distance = Vector3.Distance(jointPositions[i], jointPositions[i + 1]);
                    float rotio = boneLengths[i] / distance;
                    jointPositions[i] = (1 - rotio) * jointPositions[i + 1] + rotio * jointPositions[i];
                    jointPositions[i] = jointPositions[i+1] + (jointPositions[i] - jointPositions[i+1]).normalized * boneLengths[i];
                }

                // 2. 순방향 단계
                jointPositions[0] = joints[0].position; // 루트를 원래 위치로 고정
                for (int i = 0; i < joints.Length - 1; i++)
                {
                    jointPositions[i + 1] = jointPositions[i] + (jointPositions[i + 1] - jointPositions[i]).normalized * boneLengths[i];
                }
                // 끝점과 목표가 충분히 가까워지면 반복 중단
                if (Vector3.Distance(jointPositions[joints.Length - 1], target.position) < tolerance)
                {
                    break;
                }
            }
        }
         // 최종 위치를 관절에 적용하여 회전값 계산
        for (int i = 0; i < joints.Length - 1; i++)
        {
            Vector3 direction = (jointPositions[i+1] - jointPositions[i]).normalized;
            //연결된 방향을 앞으로 지정해서 회전
            joints[i].rotation = Quaternion.FromToRotation(joints[i].up, direction) * joints[i].rotation;
        }
    }
}
