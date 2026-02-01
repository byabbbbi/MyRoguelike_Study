using UnityEngine;

public class Billboard : MonoBehaviour
{
    // 실제로 회전시킬 대상(스프라이트를 가진 녀석)을 저장할 변수
    private Transform targetTransform;

    void Start()
    {
        // 1. 먼저 이 스크립트가 붙은 오브젝트(부모)에 스프라이트가 있는지 찾아봅니다.
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        // 2. 없다면, 자식 오브젝트들 중에서 스프라이트를 가진 녀석을 찾아봅니다.
        if (sr == null)
        {
            sr = GetComponentInChildren<SpriteRenderer>();
        }

        // 3. 찾았다면, 그 녀석의 트랜스폼(위치/회전 담당)을 타겟으로 설정합니다.
        if (sr != null)
        {
            targetTransform = sr.transform;
        }
        else
        {
            // 만약 아무리 찾아도 없다면 경고 메시지를 띄웁니다.
            Debug.LogWarning($"{gameObject.name}에 SpriteRenderer가 없습니다! 빌보드가 작동하지 않습니다.");
        }
    }

    void LateUpdate()
    {
        // 타겟을 찾았고, 메인 카메라도 있다면
        if (targetTransform != null && Camera.main != null)
        {
            // 타겟(그림)의 정면 방향만 카메라 방향으로 맞춥니다.
            // 부모 오브젝트는 회전하지 않고 그대로 유지됩니다.
            targetTransform.forward = Camera.main.transform.forward;
        }
    }
}