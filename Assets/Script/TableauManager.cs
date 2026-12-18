using UnityEngine;
using System.Collections.Generic;

public class TableauManager : MonoBehaviour
{
  public LigneTableau prefabLigne;
  public Transform conteneur; // objet Tableau
  public PaletteCouleurs palette;

  private int prochainId =1;
  private readonly List<LigneTableau> lignes = new List<LigneTableau>();

  void Start()
  {
    AjouterLigne(null);
  }

  //Ajoute une ligne après la ligne précédente
  public void AjouterLigne(LigneTableau apres)
    {
        LigneTableau ligne = Instantiate(prefabLigne, conteneur);
        ligne.Init(prochainId++, this);

        int index = apres == null ? lignes.Count : lignes.IndexOf(apres) + 1;
        lignes.Insert(index, ligne);
        ligne.transform.SetSiblingIndex(index+1); // +1 car l'en-tête est en position 0
    }

    public void SupprimerLigne(LigneTableau ligne)
    {
        if (lignes.Count <= 1) return; // on garde toujours au moins une ligne
        lignes.Remove(ligne);
        Destroy(ligne.gameObject);
    }
}
