using UnityEngine;

public class CameraMove : MonoBehaviour
{
    //  追従対象
    public Transform target;

    //  オフセット（後ろ＆上）
    Vector3 offset = new Vector3(0, 3, -6);

    //  追従の遅れ
    float smoothTime = 0f;

    //  見る速度
    float rotationSpeed = 5f;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null) return;
        // ① 目標位置（ターゲットの後ろ）
        Vector3 targetPos = target.position + target.forward * offset.z + target.up * offset.y + target.right * offset.x;

        // ② スムーズ追従
        transform.position = Vector3.SmoothDamp(transform.position,targetPos,ref velocity,smoothTime);

        // ③ 向きを追従（少し滑らかに）
        Quaternion lookRotation =Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation,lookRotation,rotationSpeed * Time.deltaTime);
    }
}
