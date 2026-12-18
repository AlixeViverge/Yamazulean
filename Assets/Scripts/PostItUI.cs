using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PostItUI : MonoBehaviour
{
    public TMP_Text titreText;
    public TMP_Text dureeText;
    public Image imagePostIt;
    public Image fondPostIt;

    public void Initialiser(string titre, float duree, Sprite image, Color couleur)
    {
        titreText.text = titre;
        dureeText.text = duree.ToString("0.##") + " secondes";

        imagePostIt.sprite = image;
        imagePostIt.enabled = image != null;

        fondPostIt.color = couleur;
    }
}
