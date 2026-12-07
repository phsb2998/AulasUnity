using UnityEngine;

public class LiteralmenteGambiarra : MonoBehaviour
{
    private SpriteRenderer render_;
    private Sprite original_;

    private void Start()
    {
        render_ = GetComponent<SpriteRenderer>();
        original_ = render_.sprite;
    }

    private void OnTransformChildrenChanged()
    {
        Gambiaitem item = GetComponentInChildren<Gambiaitem>();

        if (item)
        {
            render_.sprite = item.spr;
            render_.color = item.clr;
            item.eenum = "pato";
        }
        else
        {
            render_.sprite = original_;
            render_.color = Color.white;
        }
    }
}
