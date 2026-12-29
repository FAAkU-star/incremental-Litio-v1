using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class ZoneNavigator : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Rigidbody2D player;
    [SerializeField] private Transform[] zones; //de izquierda a derecha: bomba, pileton
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;
    [SerializeField] private int current = 1; //zona inicial: la bomba
    [SerializeField] private float entryOffset = 7f;

    private void Start() => UpdateButtons();

    //llamados de las flechas de la UI
    public void Next() => Travel(1);
    public void Previous() => Travel(-1);

    private void Travel(int step)
    {
        int target = current + step;
        if (target < 0 || target >= zones.Length) return;

        current = target;

        Vector3 center = zones[current].position;

        //la camara conserva la posicion ne z para seguir viendo la escena
        cameraTransform.position = new Vector3(center.x, center.y, cameraTransform.position.z);

        //si el jugador va a la izquierda, lo ponemos a la derecha de la zona, y viceversa
        player.position = new Vector2(center.x - step * entryOffset, player.position.y);

        UpdateButtons();
    }
    private void UpdateButtons()
    {
        leftButton.gameObject.SetActive(current > 0);
        rightButton.gameObject.SetActive(current < zones.Length - 1);
    }

}
