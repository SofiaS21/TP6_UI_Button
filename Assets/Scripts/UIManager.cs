using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_InputField input_IngresosMensajes;
    public TMP_InputField input_IngresosNumero;
    public TextMeshProUGUI txtMensaje;
    public TextMeshProUGUI txtInputNumeroIngresado;
    public int numeroIngresado;

    // Start is called before the first frame update
    void Start()
    {
        txtMensaje.gameObject.SetActive(false);
    }

    public void MostrarMensaje()
    {
        txtMensaje.text = input_IngresosMensajes.text;
        txtMensaje.gameObject.SetActive(true);
        numeroIngresado = int.TryParse(input_IngresosNumero.text);
        txtInputNumeroIngresado.text = (numeroIngresado * numeroIngresado).ToString();
    }

}
