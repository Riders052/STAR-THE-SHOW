using UnityEngine;

public class CamZoomer : MonoBehaviour
{
    public float targetSize;
    public float restSize;
    public Vector2 targetPosition;
    public Vector2 restPosition;
    public Transform player;
    public Vector2 zoomInArea;
    public Location lobbyLocation;
    public GameState gameState;
    public float speed;

    private void Start() {
        gameState.location.name = "";
    }

    private void Update() {
        if (gameState.location.name == lobbyLocation.data.name)
        {
            if(new Bounds(targetPosition, zoomInArea).Contains(player.position))
            {
                Camera.main.transform.position = Vector2.Lerp(
                    Camera.main.transform.position,
                    targetPosition,
                    1f - Mathf.Exp(-speed * Time.deltaTime)
                );

                Camera.main.orthographicSize = Mathf.Lerp(
                    Camera.main.orthographicSize,
                    targetSize,
                    1f - Mathf.Exp(-speed * Time.deltaTime)
                );
            }
            else
            {
                Camera.main.transform.position = Vector2.Lerp(
                    Camera.main.transform.position,
                    restPosition,
                    1f - Mathf.Exp(-speed * Time.deltaTime)
                );

                Camera.main.orthographicSize = Mathf.Lerp(
                    Camera.main.orthographicSize,
                    restSize,
                    1f - Mathf.Exp(-speed * Time.deltaTime)
                );
            }
        }

        Camera.main.transform.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y, -10);
    }


    void OnDrawGizmos()
    {
        GizmosUtilities.DrawRectangle(targetPosition, zoomInArea, Color.darkBlue, 1/16f);

        float halfHeight = targetSize;

        float halfWidth = halfHeight * Camera.main.aspect;

        float width = halfWidth * 2f;
        float height = halfHeight * 2f;

        GizmosUtilities.DrawRectangle(targetPosition, new Vector2(width, height), Color.darkBlue);
    }
}
