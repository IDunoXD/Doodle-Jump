using UnityEngine;

public class BoxColliderScaler : MonoBehaviour
{
	[SerializeField] private RectTransform rectTransform;
    [SerializeField] private BoxCollider2D boxCollider;

	private void OnValidate()
	{
		boxCollider.size = new Vector2(rectTransform.rect.width, rectTransform.rect.height);
	}

	private void OnRectTransformDimensionsChange()
	{
		boxCollider.size = new Vector2(rectTransform.rect.width, rectTransform.rect.height);
	}
}
