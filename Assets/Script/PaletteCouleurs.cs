using System;
using UnityEngine;
using UnityEngine.UI;

public class PaletteCouleurs : MonoBehaviour
{
    public Button[] boutons;   // les 9 boutons de couleur

    private Action<Color> surChoix;
    private bool initialisee;
    private int frameOuverture;

    public void Ouvrir(RectTransform cible, Action<Color> callback)
    {
        if (!initialisee)
        {
            foreach (Button b in boutons)
            {
                Button bouton = b; // copie locale pour la lambda
                bouton.onClick.AddListener(() => Choisir(bouton.image.color));
            }
            initialisee = true;
        }

        surChoix = callback;

        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        RectTransform rt = (RectTransform)transform;
        RectTransform canvasRect = (RectTransform)rt.root;

        // coins du bouton cliqué : 0 = bas-gauche, 1 = haut-gauche
        Vector3[] coins = new Vector3[4];
        cible.GetWorldCorners(coins);

        // par défaut : sous le bouton
        rt.pivot = new Vector2(0, 1);
        rt.position = coins[0];

        Vector3[] p = new Vector3[4];
        Vector3[] c = new Vector3[4];
        rt.GetWorldCorners(p);
        canvasRect.GetWorldCorners(c);

        // dépasse en bas : on la place au-dessus du bouton
        if (p[0].y < c[0].y)
        {
            rt.pivot = new Vector2(0, 0);
            rt.position = coins[1];
            rt.GetWorldCorners(p);
        }

        // dépasse à droite
        if (p[2].x > c[2].x)
            rt.position += new Vector3(c[2].x - p[2].x, 0, 0);

        // dépasse à gauche
        if (p[0].x < c[0].x)
            rt.position += new Vector3(c[0].x - p[0].x, 0, 0);

        frameOuverture = Time.frameCount;
    }

    void Choisir(Color couleur)
    {
        surChoix?.Invoke(couleur);
        Fermer();
    }

    public void Fermer()
    {
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) &&
            Time.frameCount != frameOuverture &&
            !RectTransformUtility.RectangleContainsScreenPoint(
                (RectTransform)transform, Input.mousePosition, null))
        {
            Fermer();
        }
    }
}