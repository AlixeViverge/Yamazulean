using UnityEngine;
using TMPro;

public class PostesManager : MonoBehaviour
{
    public TMP_InputField nombrePostesInput;
    public Transform postesContainer;
    public GameObject postePrefab;

    void Start()
    {
        nombrePostesInput.onValueChanged.AddListener(UpdatePostes);
        UpdatePostes(nombrePostesInput.text);
    }

    void UpdatePostes(string value)
    {
        // Supprimer les anciens postes
        foreach (Transform child in postesContainer)
        {
            Destroy(child.gameObject);
        }

        // Vérifier la valeur saisie
        if (!int.TryParse(value, out int nombrePostes))
            return;

        nombrePostes = Mathf.Clamp(nombrePostes, 0, 100);

        // Créer les nouveaux postes
        for (int i = 1; i <= nombrePostes; i++)
        {
            GameObject poste = Instantiate(postePrefab, postesContainer);

            TMP_Text texte = poste.GetComponent<TMP_Text>();
            texte.text = "Poste " + i;
        }
    }
}