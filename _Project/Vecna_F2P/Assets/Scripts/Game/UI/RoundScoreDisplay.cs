using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class RoundScoreDisplay : MonoBehaviour
{
    [Header("Child Images")]
    [SerializeField] private Image _topImage;
    [SerializeField] private Image _middleImage;
    [SerializeField] private Image _bottomImage;

    [Header("Team Sprites")]
    [SerializeField] private Sprite _greenTeamScoreSprite;
    [SerializeField] private Sprite _redTeamScoreSprite;

    private Sprite _defaultTopSprite;
    private Sprite _defaultMiddleSprite;
    private Sprite _defaultBottomSprite;

    private void Awake()
    {
        CacheChildImages();
        CacheDefaultSprites();
        RefreshFromGameManager();
    }

    private void OnEnable()
    {
        GameManager.OnScoreChanged += ApplyScore;
        RefreshFromGameManager();
    }

    private void OnDisable()
    {
        GameManager.OnScoreChanged -= ApplyScore;
    }

    private void OnValidate()
    {
        CacheChildImages();
        CacheDefaultSprites();
    }

    private void CacheChildImages()
    {
        if (_topImage != null && _middleImage != null && _bottomImage != null)
            return;

        Image[] lChildImages = GetComponentsInChildren<Image>(true)
            .Where(pImage => pImage.transform != transform)
            .ToArray();

        if (_topImage == null)
            _topImage = FindImageByName(lChildImages, "top") ?? GetImageAt(lChildImages, 0);

        if (_middleImage == null)
            _middleImage = FindImageByName(lChildImages, "mid", "middle", "center", "centre") ?? GetImageAt(lChildImages, 1);

        if (_bottomImage == null)
            _bottomImage = FindImageByName(lChildImages, "bot", "bottom") ?? GetImageAt(lChildImages, 2);
    }

    private void CacheDefaultSprites()
    {
        if (_topImage != null)
            _defaultTopSprite = _topImage.sprite;

        if (_middleImage != null)
            _defaultMiddleSprite = _middleImage.sprite;

        if (_bottomImage != null)
            _defaultBottomSprite = _bottomImage.sprite;
    }

    private void RefreshFromGameManager()
    {
        if (GameManager.Instance == null)
            return;

        ApplyScore(GameManager.Instance.RedTeamWins, GameManager.Instance.GreenTeamWins);
    }

    private void ApplyScore(int pRedTeamWins, int pGreenTeamWins)
    {
        if (_topImage == null || _middleImage == null || _bottomImage == null)
            return;

        _topImage.sprite = pGreenTeamWins > 0 ? _greenTeamScoreSprite : _defaultTopSprite;
        _bottomImage.sprite = pRedTeamWins > 0 ? _redTeamScoreSprite : _defaultBottomSprite;

        if (pGreenTeamWins > 1)
        {
            _middleImage.sprite = _greenTeamScoreSprite;
            return;
        }

        if (pRedTeamWins > 1)
        {
            _middleImage.sprite = _redTeamScoreSprite;
            return;
        }

        _middleImage.sprite = _defaultMiddleSprite;
    }

    private static Image FindImageByName(Image[] pImages, params string[] pNameHints)
    {
        foreach (Image lImage in pImages)
        {
            string lName = lImage.name.ToLowerInvariant();
            foreach (string lHint in pNameHints)
            {
                if (lName.Contains(lHint))
                    return lImage;
            }
        }

        return null;
    }

    private static Image GetImageAt(Image[] pImages, int pIndex)
    {
        return pIndex >= 0 && pIndex < pImages.Length ? pImages[pIndex] : null;
    }
}
