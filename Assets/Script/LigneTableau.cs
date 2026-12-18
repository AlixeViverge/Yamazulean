using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LigneTableau : MonoBehaviour
{
    [Header ("Cellules")]
    public TMP_Text textId;
    public TMP_InputField champIntitule;
    public TMP_InputField champTemps;
    public Image apercuImage; // image enfant du bouton image
    public Image apercuCouleur; //image du bouton couleur

    [Header("Boutons")]
    public Button boutonImage;
    public Button boutonCouleur;
    public Button boutonAjouter;
    public Button boutonSupprimer;


    public int Id {get; private set;}
    public string Intitule => champIntitule.text;
    private PaletteCouleurs palette;

    public float Temps=>
        float.TryParse(champTemps.text, System.Globalization.NumberStyles.Float,
                       System.Globalization.CultureInfo.InvariantCulture, out float t) ? t : 0f;
    public Color Couleur => apercuCouleur.color;

    public void Init(int id, TableauManager tableau)
    {
        Id = id;
        textId.text = id.ToString();

        palette = tableau.palette;

        boutonAjouter.onClick.AddListener(() => tableau.AjouterLigne(this));
        boutonSupprimer.onClick.AddListener(() => tableau.SupprimerLigne(this));
        boutonCouleur.onClick.AddListener(OuvrirPalette);
    }

        void OuvrirPalette()
    {
        palette.Ouvrir((RectTransform)boutonCouleur.transform, c =>
        {
            if (apercuCouleur != null) apercuCouleur.color = c;
        });
    }

}
