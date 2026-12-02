using UnityEngine;

// Вішається на 3D-об'єкт: коли на нього наведено промінь, поряд з'являється інформаційна картка.
public class InfoCardTarget : MonoBehaviour
{
    public string title = "OBJECT";
    [TextArea] public string body = "";
}
