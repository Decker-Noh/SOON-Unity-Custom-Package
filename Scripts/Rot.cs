using UnityEngine;

public class Rot : MonoBehaviour
{
    public float rotationSpeed = 10f;

    // Update is called once per frame
    void Update()
    {
        // 1. Transform.Rotate 사용 (Y축 회전)
        // 매 프레임마다 Y축을 기준으로 rotationSpeed * Time.deltaTime 만큼 회전
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        // 2. Quaternion.Euler 사용 (절대 회전값)
        // 회전값을 직접 계산하여 적용하는 방식
        // transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y + rotationSpeed * Time.deltaTime, 0);
    }
}
