using Unity.Mathematics;
using UnityEngine;

public class CCDIK : MonoBehaviour
{
    public Transform[] bones;
    public Transform target;
    public float tolerance = 0.001f;
    public int maxIterations = 15;

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(bones[bones.Length - 1].position, target.position) > tolerance)
        {
            for (int iteration = 0; iteration < maxIterations; iteration++)
            {
                for (int i = bones.Length - 2; i >= 0; i--)
                {
                    Vector3 toEnd = bones[bones.Length - 1].position - bones[i].position;
                    Vector3 toTarget = target.position - bones[i].position;

                    // 올바른 회전 축을 계산
                    Vector3 rotationAxis = Vector3.Cross(toEnd, toTarget).normalized;
                    
                    // 두 벡터 사이의 각도 계산
                    float angle = Vector3.Angle(toEnd, toTarget);

                    // 계산된 축과 각도를 사용하여 회전 적용
                    bones[i].rotation = Quaternion.AngleAxis(angle, rotationAxis) * bones[i].rotation;

                    if (Vector3.Distance(bones[bones.Length - 1].position, target.position) <= tolerance)
                        return;
                }
            }
        }
    }
}
