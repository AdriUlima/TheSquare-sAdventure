using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FirmaBitmap : MonoBehaviour
{
    [SerializeField] private RawImage rawImage;
    [SerializeField] private int anchoTextura = 512, altoTextura = 256;
    [SerializeField] private int grosorPincel = 3;
    private Texture2D texturaFirma;
    private Vector2? ultimoPunto = null;
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private EventTrigger trigger;

    void Start()
    {
        texturaFirma = new Texture2D(anchoTextura, altoTextura, TextureFormat.Alpha8, false); //Alpha8 (1 byte por píxel) o R8 para optimizar memoria interna
        rawImage.texture = texturaFirma;

        ResetRawImage();
    }

    private void ResetRawImage()
    {
        Color32[] aux = texturaFirma.GetPixels32();
        System.Array.Clear(aux, 0, aux.Length);
        texturaFirma.SetPixels32(aux);
        texturaFirma.Apply();
        ultimoPunto = null;
    }

    public void UltimoPuntoNull() => ultimoPunto = null;

    public void ProcesarDibujo(BaseEventData d)
    {
        PointerEventData data = (PointerEventData)d;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, data.position, data.pressEventCamera, out Vector2 puntoLocal))
        {
            static int CalculateTex(float n1, float sizeRect, int sizeTextura)
            {
                float normal = n1 / sizeRect;
                return Mathf.Clamp((int)(normal * sizeTextura), 0, sizeTextura - 1);
            }

            int texX = CalculateTex(puntoLocal.x - rectTransform.rect.x, rectTransform.rect.width, anchoTextura);
            int texY = CalculateTex(puntoLocal.y - rectTransform.rect.y, rectTransform.rect.height, altoTextura);
            Vector2 puntoActual = new(texX, texY);
            if (ultimoPunto.HasValue) DibujarLinea(ultimoPunto.Value, puntoActual); //Dibuja una línea entre el último cuadro y el actual (evita huecos al mover rápido)
            else DibujarCirculo(texX, texY);
            ultimoPunto = puntoActual;
            texturaFirma.Apply();
        }
    }

    private void DibujarLinea(Vector2 inicio, Vector2 fin)
    {
        float distancia = Vector2.Distance(inicio, fin);
        for (float i = 0; i < distancia; i += 1f)
        {
            float t = i / distancia;
            int x = (int)Mathf.Lerp(inicio.x, fin.x, t);
            int y = (int)Mathf.Lerp(inicio.y, fin.y, t);
            DibujarCirculo(x, y);
        }
    }

    private void DibujarCirculo(int cx, int cy)
    {
        for (int x = -grosorPincel; x <= grosorPincel; x++)
        {
            for (int y = -grosorPincel; y <= grosorPincel; y++)
            {
                if (x * x + y * y <= grosorPincel * grosorPincel)
                {
                    int px = cx + x, py = cy + y;
                    if (px >= 0 && px < anchoTextura && py >= 0 && py < altoTextura) texturaFirma.SetPixel(px, py, Color.black);
                }
            }
        }
    }

    public byte[] ObtenerBytesPNG() => texturaFirma.EncodeToPNG();
}