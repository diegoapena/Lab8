using UnityEngine;

public class Inventario : MonoBehaviour
{
    public int cantidadPociones = 3;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            try
            {
                Usarpocion();
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("ERROR: " + e.Message);
            }
        }
    }

    void Usarpocion()
    {
        if (cantidadPociones <= 0)
        {
            throw new System.Exception("Te quedaste sin pociones");
        }

        cantidadPociones--;
        Debug.Log("Usaste una pocion. Pociones restantes: " + cantidadPociones);
    }


}

