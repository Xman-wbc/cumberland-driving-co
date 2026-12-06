using UnityEngine;

public class LimitCamera : MonoBehaviour
{
    public GameObject Player; 

   private void LateUpdate()
    {
        transform.position = new Vector3(Player.transform.position.x , 40, Player.transform.position.z);

         // Match the player's Y-axis rotation
        transform.rotation = Quaternion.Euler(55f, Player.transform.eulerAngles.y, 0f);
   }
}
