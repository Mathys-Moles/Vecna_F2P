using UnityEngine;
using UnityEngine.UI;

public class BottomButtonsSwitch : BaseButton
{
    [SerializeField] private Image _Image;
    [SerializeField] private Text _Text;
    [SerializeField] private BottomButtonsSwitch[] _Buttons;
    [SerializeField] bool _IsUp = false;

    private Vector3 _Position;
    private void Start()
    {
        _Position = transform.position;
        if (_IsUp == true) OnClick();
    }

    protected override void OnClick()
    {
        _Image.enabled = false;
        _Text.enabled = true;
        //Add move up
        if(!_IsUp)transform.position += Vector3.up * 20;
        for (int i = 0; i < _Buttons.Length; i++)
        {
            _Buttons[i].TextSwitch();
        }
        _IsUp = true;
    }

    public void TextSwitch()
    {
        _Image.enabled = true;
        _Text.enabled = false;
        //Add move down
        transform.position = _Position;
        _IsUp = false;

    }
}
