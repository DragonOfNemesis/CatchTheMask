using UnityEngine;

public abstract class EntityView : MonoBehaviour, IView
{
    public virtual void DestroyView()
    {
        Destroy(this);
    }

    public virtual void Hide()
    {
        gameObject.SetActive(false);
    }

    public virtual void Show()
    {
        gameObject.SetActive(true);
    }
}
