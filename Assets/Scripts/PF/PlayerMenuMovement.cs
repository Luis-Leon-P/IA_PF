using UnityEngine;

public class PlayerMenuMovement : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 200f;

    private RectTransform rectTransform;
    private float screenWidth;
    private float objectWidth;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        // Obtener el ancho de la pantalla
        screenWidth = ((RectTransform)rectTransform.parent).rect.width;

        // Obtener el ancho del personaje
        objectWidth = rectTransform.rect.width;

        // Posición inicial fuera de la pantalla izquierda
        rectTransform.anchoredPosition = new Vector2(
            -screenWidth / 2 - objectWidth / 2,
            rectTransform.anchoredPosition.y
        );
    }

    private void Update()
    {
        // Mover al personaje hacia la derecha
        rectTransform.anchoredPosition +=
            Vector2.right * moveSpeed * Time.deltaTime;

        // Comprobar si salió completamente por la derecha
        if (rectTransform.anchoredPosition.x >
            screenWidth / 2 + objectWidth / 2)
        {
            // Reaparecer por la izquierda
            rectTransform.anchoredPosition = new Vector2(
                -screenWidth / 2 - objectWidth / 2,
                rectTransform.anchoredPosition.y
            );
        }
    }
}

