using UnityEngine;



public class Customize : MonoBehaviour
{
    [SerializeField] private GameObject carPrefab;

    [SerializeField] private Material _black;
    [SerializeField] private Material _blue;
    [SerializeField] private Material _green;
    [SerializeField] private Material _grey;
    [SerializeField] private Material _orange;
    [SerializeField] private Material _yellow;
    [SerializeField] private Material _purple;
    [SerializeField] private Material _red;
    [SerializeField] private Material _pink;
    [SerializeField] private Material _white;

    [SerializeField] private MeshRenderer[] interior;

    private void Awake()
    {
       

        int colorIndex = PlayerPrefs.GetInt("InteriorColor", 0);
        switch (colorIndex)
        {
            case 0: Apply(_black); break;
            case 1: Apply(_blue); break;
            case 2: Apply(_green); break;
            case 3: Apply(_grey); break;
            case 4: Apply(_orange); break;
            case 5: Apply(_yellow); break;
            case 6: Apply(_purple); break;
            case 7: Apply(_red); break;
            case 8: Apply(_pink); break;
            case 9: Apply(_white); break;
        }
    }


    private void Apply(Material mat)
    {
        foreach (MeshRenderer r in interior)
        {
            r.material = mat;
        }
    }



    public void OnBlack()
    {
        PlayerPrefs.SetInt("InteriorColor", 0);
        Apply(_black);
    }

    public void OnBlue()
    {
        PlayerPrefs.SetInt("InteriorColor", 1);
        Apply(_blue);
    }

    public void OnGreen()
    {
        PlayerPrefs.SetInt("InteriorColor", 2);
        Apply(_green);
    }

    public void OnGrey()
    {
        PlayerPrefs.SetInt("InteriorColor", 3);
        Apply(_grey);
    }

    public void OnOrange()
    {
        PlayerPrefs.SetInt("InteriorColor", 4);
        Apply(_orange);
    }

    public void OnYellow()
    {
        PlayerPrefs.SetInt("InteriorColor", 5);
        Apply(_yellow);
    }

    public void OnPurple()
    {
        PlayerPrefs.SetInt("InteriorColor", 6);
        Apply(_purple);
    }

    public void OnRed()
    {
        PlayerPrefs.SetInt("InteriorColor", 7);
        Apply(_red);
    }

    public void OnPink()
    {
        PlayerPrefs.SetInt("InteriorColor", 8);
        Apply(_pink);
    }

    public void OnWhite()
    {
        PlayerPrefs.SetInt("InteriorColor", 9);
        Apply(_white);
    }





}
