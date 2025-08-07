using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class text : MonoBehaviour
{
    public float delay = 0.01f; // Задержка между отображением букв

    private Text phraseText; // Текстовый компонент для отображения
    private string fullText; // Полный текст для отображения

    void Start()
    {
        // Получаем компонент Text с текущего GameObject
        phraseText = GetComponent<Text>();
        if (phraseText != null)
        {
            // Сохраняем текущий текст компонента
            fullText = phraseText.text;
            // Запускаем корутину для отображения текста
            StartCoroutine(ShowText(fullText));
        }
        else
        {
            Debug.LogError("Text component not found on the GameObject.");
        }
    }

    private IEnumerator ShowText(string fullText)
    {
        phraseText.text = ""; // Очищаем текстовый компонент

        foreach (char letter in fullText)
        {
            phraseText.text += letter; // Добавляем букву к тексту
            yield return new WaitForSeconds(delay); // Ждем заданное время
        }
    }
}
