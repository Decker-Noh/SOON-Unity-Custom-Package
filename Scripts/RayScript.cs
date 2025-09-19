using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
public class RayScript : MonoBehaviour
{
    public LayerMask targetRayer;
    public float maxDistance = 1f;
    public float mDistance = 1f;

    Vector3 startPoint; // 발을 떼는 시작 위치
    Vector3 target;
    public Transform targetJoint;
    void Start()
    {
        startPoint = targetJoint.position;
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, maxDistance, targetRayer))
        {
            target = hit.point;
            StartCoroutine(MoveLeg(target));
        }
    }
    // Update is called once per frame
    void Update()
    {
        // tip2.position = tip.position;
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, maxDistance, targetRayer))
        {
            if (Vector3.Distance(hit.point, target) > mDistance)
            {
                startPoint = target;
                target = hit.point;
                StartCoroutine(MoveLeg(target));
                Debug.Log("한번이면되지않소");
            }

        }
    }

    public float maxLiftHeight = 0.02f; // 포물선의 최고점 높이 (다리가 가장 높이 들리는 정도)
    public float moveDuration = 2;    // 한 걸음 이동에 걸리는 시간

    private float elapsedTime = 0f;
    public Transform tip;
    public Transform tip2;

    public void FMoveLeg(Vector3 endPoint)
    {

        StartCoroutine(MoveLeg(endPoint));
    }

    IEnumerator MoveLeg(Vector3 endPoint)
    {
        while (true)
        {
            // 이동이 완료되면 다음 걸음을 준비하거나 스크립트를 비활성화
            if (elapsedTime >= moveDuration)
            {
                // 다음 걸음 로직 (예: 시작점과 끝점 바꾸기)
                // ...
                elapsedTime = 0;
                yield break;
            }

            elapsedTime += Time.deltaTime;
            Debug.Log(elapsedTime);
            // 현재 이동 진행도 (0.0 ~ 1.0)
            float t = elapsedTime / moveDuration;

            // 1. 수평 이동: 시작점에서 끝점까지 직선으로 이동
            Vector3 currentPosition = Vector3.Lerp(startPoint, endPoint, t);

            // 2. 수직 이동: 포물선 궤적을 위해 y축 위치 조정
            // t*(1-t)는 t가 0.5일 때 최대값인 0.25를 가지는 이차 함수입니다.
            // 이 값을 이용해 다리가 들리는 정도를 조절
            currentPosition.y += maxLiftHeight * t * (1 - t) * 4;

            // * 4를 곱한 이유는 t * (1-t)의 최대값이 0.25이므로,
            // 이를 1.0으로 만들어 maxLiftHeight를 그대로 적용하기 위함입니다.

            targetJoint.position = currentPosition;
            yield return null;
            if (Vector3.Distance(transform.position, endPoint) < 0.01f)
            {
                Debug.Log("이동완료, 코루틴 종료");
                elapsedTime = 0;
                yield break;
            }

        }

    }
}  
