using System.Collections.Generic;
using UnityEngine;
using Meta.XR.MRUtilityKit; // 네임스페이스 추가

public class EffectMeshAttach : MonoBehaviour
{
    public float snapDistance = 0.5f; // 메쉬에 붙는 최대 거리
    private EffectMesh effectMesh;   // EffectMesh 스크립트 참조
    private List<Collider> colliders; // EffectMesh의 Colliders

    void Start()
    {
        // BoxCollider 추가 및 설정
        BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
        boxCollider.center = Vector3.zero;  // 중심 설정
        boxCollider.size = new Vector3(0.5f, 0.3f, 0.05f); // 크기 설정
        boxCollider.isTrigger = true; // 트리거로 설정 (필요 시)

        // Rigidbody 추가 및 설정
        Rigidbody rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true; // 물리 연산 비활성화

        // EffectMesh 스크립트 가져오기
        GameObject effectMeshObject = GameObject.Find("[BuildingBlock] Effect Mesh");
        if (effectMeshObject != null)
        {
            effectMesh = effectMeshObject.GetComponent<EffectMesh>();
            if (effectMesh != null)
            {
                if (effectMesh.Colliders)
                {
                    colliders = new List<Collider>();
                    foreach (Transform child in effectMeshObject.transform)
                    {
                        Collider collider = child.GetComponent<Collider>();
                        if (collider != null)
                        {
                            colliders.Add(collider);
                        }
                    }
                }
                else
                {
                    Debug.LogWarning("EffectMesh does not have Colliders enabled.");
                }
            }
            else
            {
                Debug.LogError("EffectMesh script not found on the object!");
            }
        }
        else
        {
            Debug.LogError("EffectMesh GameObject not found!");
        }
    }

    void Update()
    {
        if (colliders == null || colliders.Count == 0)
            return;

        Collider closestCollider = null;
        float closestDistance = float.MaxValue;
        Vector3 closestPoint = Vector3.zero;

        // 모든 Colliders에서 가장 가까운 지점 찾기
        foreach (Collider collider in colliders)
        {
            if (collider == null) continue;

            Vector3 point = collider.ClosestPoint(transform.position);
            float distance = Vector3.Distance(transform.position, point);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPoint = point;
                closestCollider = collider;
            }
        }

        // 가장 가까운 Collider와의 거리 확인
        if (closestDistance <= snapDistance && closestCollider != null)
        {
            Debug.Log($"Snapping to EffectMesh Collider: {closestCollider.name}");
            SnapToSurface(closestPoint);
        }
    }

    private void SnapToSurface(Vector3 targetPosition)
    {
        // 표면으로 위치 이동
        transform.position = targetPosition;

        // 디버그 메시지
        Debug.Log($"Snapped to Position: {targetPosition}");
    }

    void OnDrawGizmos()
    {
        // 충돌 영역 시각화
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, snapDistance);
    }
}
