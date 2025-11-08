using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.AI;
using TMPro;
using UnityEngine;

public class Ollama_Handler : MonoBehaviour
{
    public TMP_InputField inputText;
    public TMP_Text outputText;


    public void Run()
    {
        outputText.text = "Running...";
        ProcessTheConversation();
    }

    public async Task ProcessTheConversation()
    {
        IChatClient chatClient = new OllamaChatClient(new Uri("http://localhost:11434"),"tinyllama");
        Debug.Log("Running...");
        var response = await chatClient.CompleteAsync(inputText.text);
        Debug.Log("Done");
        outputText.text = response.ToString();
    }
}
