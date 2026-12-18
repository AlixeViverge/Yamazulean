using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PostItManager : MonoBehaviour
{
    [Header("Popup")]
    public GameObject popupPostIt;

    [Header("Champs")]
    public TMP_InputField inputTitre;
    public TMP_InputField inputDuree;
    public TMP_Dropdown dropdownImage;
    public TMP_Dropdown dropdownCouleur;

    [Header("Post-it")]
    public Transform contentPostIt;
    public GameObject postItPrefab;

    [Header("Images disponibles")]
    public List<Sprite> imagesDisponibles;

    private Color[] couleurs =
    {
        HexToColor("#FFDD78"),
        HexToColor("#C4DB91"),
        HexToColor("#B5EAD7"),
        HexToColor("#E694D7")
    };

    private static Color HexToColor(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color couleur);
        return couleur;
    }

    public void OuvrirPopup()
    {
        popupPostIt.SetActive(true);
    }

    public void FermerPopup()
    {
        popupPostIt.SetActive(false);
    }

    public void AjouterPostIt()
    {
        string titre = inputTitre.text;

        if (string.IsNullOrWhiteSpace(titre))
        {
            Debug.LogWarning("Veuillez saisir un titre.");
            return;
        }

        if (!float.TryParse(
            inputDuree.text.Replace(',', '.'),
            System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture,
            out float duree) || duree <= 0)
        {
            Debug.LogWarning("Veuillez saisir une durée valide.");
            return;
        }

        Sprite image = null;

        if (dropdownImage.value < imagesDisponibles.Count)
        {
            image = imagesDisponibles[dropdownImage.value];
        }

        int indexCouleur = Mathf.Clamp(
            dropdownCouleur.value, 0, couleurs.Length - 1
        );

        Color couleur = couleurs[indexCouleur];

        GameObject nouveauPostIt = Instantiate(postItPrefab, contentPostIt);

        PostItUI postItUI = nouveauPostIt.GetComponent<PostItUI>();

        postItUI.Initialiser(titre, duree, image, couleur);

        inputTitre.text = "";
        inputDuree.text = "";

        dropdownImage.value = 0;
        dropdownCouleur.value = 0;

        FermerPopup();
    }
}