using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class drink : MonoBehaviour
{
    public float BeerMeter = 100f;
    public int Score = 0;
    public float BeerDrinkAmmount = 10f;
    public Text BMtext;
    public Text Scoretext;
    public Text ScoreText2;
    public int money;
    public int cashloader;
    public SpriteRenderer mainSprite;
    public Sprite drinkLowFull;
    public Sprite drinkHighFull;
    public Sprite drinklowMid;
    public Sprite drinkHighMid;
    public Sprite drinkLowEmpty;
    public Sprite drinkHighEmpty;
    public Sprite sonEvent1;
    public Sprite sonEvent2;
    public Sprite MomEvent1;
    public Sprite MomEvent2;
    public Sprite DogEvent1;
    public Sprite DogEvent2;
    public Sprite NeighborEvent1;
    public Sprite NeighborEvent2;
    public GameObject thecreature;
    
    public GameObject upgradepage1;
    public GameObject upgradepage2;
    public bool beerchuggerused = false;
    public int beerchugger = 0;
    public bool dogkilledbool = false;
    public int dogkilled = 0;
    public bool neighborkilledbool = false;
    public int neighborkilled = 0;
    public bool sendmomhomebool = false;
    public int sendmomhome = 0;
    public bool disownsonbool = false;
    public int disownson = 0;
    public bool antipsychoticsbool = false;
    public int antipsychotics = 0;
    public bool widermouthbool = false;
    public int widermouthint = 0;
    public bool PEDbool = false;
    public int PEDs = 0;
    public bool drivepremiumbool = false;
    public int drivepremium = 1;
    public bool stockbool = false;
    public int stock = 0;
    public bool lightbeerbool = false;
    public int lightbeer = 0;
    

    public bool EventTrigger = false;
    public int eventrandomizer;
    public bool eventhappening = false;
    public int eventpicker;
    public bool gamerunning = false;
    public GameObject event1;
    public GameObject event2;
    public GameObject event3;
    public GameObject event4;
    public GameObject event5;
    public float starttime = 60f;
    private float timeleft_;
    public Text timertext;
    public bool timerstarter = false;
    public GameObject MainGameCanvas;
    public GameObject MenuCanvas;
    public GameObject UpgradesCanvas;
    public GameObject EndScreen;
    public AudioSource clinksfx;
    public AudioSource mainsong;
    public AudioSource menumusic;
    public AudioSource demonsfx;
    public GameObject pausemenu;
    public Text Moneydisplayer;
    public Text finalscoredisplay;
    public Text Multiplierdisplay;
    public int scoremultiplier = 1;
    public Text cashloaderdisplay;
    public Text totalmoneydisplay;
    public int stockflip= 2;
    public float beerdrinkmultiplier = 1;
    public AudioSource cash;
    public AudioSource cantbuy;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        money = PlayerPrefs.GetInt("money");
        
        demonsfx.mute = true;
    }
    // Update is called once per frame
    void Update()
    {
        beermetervoid();
        texthandler();
        eventsystem();
        starttimer();
        upgradechecker();
        PauseGame();
        moneydisplay();
    }
    public void upgradechecker()
    {
        dogkilled = PlayerPrefs.GetInt("dogkilled");
        if (dogkilled >= 1 && dogkilledbool == false)
        {
            dogkilledbool = true;
        }
        neighborkilled = PlayerPrefs.GetInt("neighborkilled");
        if (neighborkilled >= 1 && neighborkilledbool == false)
        {
            neighborkilledbool = true;
        }
        sendmomhome = PlayerPrefs.GetInt("sendmomhome");
        if (sendmomhome >= 1 && sendmomhomebool == false)
        {
            sendmomhomebool = true;
        }
        disownson = PlayerPrefs.GetInt("disownson");
        if (disownson >= 1 && disownsonbool == false)
        {
            disownsonbool = true;
        }
        antipsychotics = PlayerPrefs.GetInt("antipsychotics");
        if (antipsychotics >= 1 && antipsychoticsbool == false)
        {
            antipsychoticsbool = true;
        }
        widermouthint = PlayerPrefs.GetInt("widermouth");
        if (widermouthint >= 1 && widermouthbool == false)
        {
            BeerDrinkAmmount += 5;
            widermouthbool = true;

        }
        PEDs = PlayerPrefs.GetInt("PEDs");
        if (PEDs >= 1 && PEDbool == false)
        {
            BeerDrinkAmmount += 10;
            PEDbool = true;
        }
        beerchugger = PlayerPrefs.GetInt("beerchugger");
        if (beerchugger >= 1 && beerchuggerused == false)
        {
            beerdrinkmultiplier += 0.2f;
            beerchuggerused = true;
        }
        drivepremium = PlayerPrefs.GetInt("drivepremium");
        if (drivepremium >= 1 && drivepremiumbool == false)
        {
            drivepremiumbool = true;
            scoremultiplier += 1;
        }
        stock = PlayerPrefs.GetInt("stocks");
        if (stock >= 1 && stockbool == false)
        {
            stockbool = true;
        }
        lightbeer = PlayerPrefs.GetInt("lightbeer");
        if (lightbeer >= 1 && lightbeerbool == false)
        {
            lightbeerbool = true;
            BeerDrinkAmmount += 15;
        }
        
        

    }

    public void Drink()
    {
        if (eventhappening == false)
        {
            if (BeerMeter >= 60)
            {
                BeerDrinkAmmount *= beerdrinkmultiplier;
                mainSprite.sprite = drinkHighFull;
                BeerMeter -= BeerDrinkAmmount;
                eventrandomizer = Random.Range(1, 6);
                StartCoroutine(returntodefaultFull());
                BeerDrinkAmmount /= beerdrinkmultiplier;
            }
            else if (BeerMeter >= 20)
            {
                BeerDrinkAmmount *= beerdrinkmultiplier;
                mainSprite.sprite = drinkHighMid;
                BeerMeter -= BeerDrinkAmmount;
                eventrandomizer = Random.Range(1, 6);
                StartCoroutine(returntodefaultMid());
                BeerDrinkAmmount /= beerdrinkmultiplier;
            }
            else if (BeerMeter <= 20)
            {
                BeerDrinkAmmount *= beerdrinkmultiplier;
                mainSprite.sprite = drinkHighEmpty;
                BeerMeter -= BeerDrinkAmmount;
                eventrandomizer = Random.Range(1, 6);
                StartCoroutine(returntodefaultempty());
                BeerDrinkAmmount /= beerdrinkmultiplier;
            }
        }
    }
    public void beermetervoid()
    {
        if (BeerMeter <= 0f)
        {
            Score += 1;
            BeerMeter = 100f;
            clinksfx.Play();

        }
    }
    public void texthandler()
    {
        BMtext.text = "beer meter: " + BeerMeter.ToString() + "%";
        Scoretext.text = "score: " + Score.ToString();

    }
    public void eventsystem()
    {
        if (eventrandomizer == 5)
        {
            EventTrigger = true;
            eventrandomizer = 0;
        }
        if (EventTrigger == true)
        {
            eventpicker = Random.Range(1, 6);
            EventTrigger = false;
        }
        if (eventpicker == 1)
        {
            if (sendmomhomebool == false)
            {
                event1.SetActive(true);
                mainSprite.sprite = MomEvent1;
                eventhappening = true;
            }

        }
        else if (eventpicker == 2)
        {
            if (neighborkilledbool == false)
            {
                event2.SetActive(true);
                mainSprite.sprite = NeighborEvent1;
                eventhappening = true;
            }

        }
        else if (eventpicker == 3)
        {
            if (dogkilledbool == false)
            {
                event3.SetActive(true);
                mainSprite.sprite = DogEvent1;
                eventhappening = true;
            }
        }
        else if (eventpicker == 4)
        {
            if (antipsychoticsbool == false)
            {
                mainsong.mute = true;
                demonsfx.mute = false;
                thecreature.SetActive(true);
                event4.SetActive(true);
                eventhappening = true;
            }

        }
        else if (eventpicker == 5)
        {
            if (disownsonbool == false)
            {
                event5.SetActive(true);
                mainSprite.sprite = sonEvent1;
                eventhappening = true;
            }

        }
    }
    public void event1void()
    {
        //mom event
        mainSprite.sprite = MomEvent2;
        eventpicker = 0;
        event1.SetActive(false);
        eventhappening = false;
        if (BeerMeter >= 60)
        {
            StartCoroutine(returntodefaultFull());
        }
        else if (BeerMeter >= 20)
        {
            StartCoroutine(returntodefaultMid());
        }
        else if (BeerMeter <= 20)
        {
            StartCoroutine(returntodefaultempty());
        }
    }
    public void event2void()
    {
        mainSprite.sprite = NeighborEvent2;
        //neighbor event
        eventpicker = 0;
        event2.SetActive(false);
        eventhappening = false;
        if (BeerMeter >= 60)
        {
            StartCoroutine(returntodefaultFull());
        }
        else if (BeerMeter >= 20)
        {
            StartCoroutine(returntodefaultMid());
        }
        else if (BeerMeter <= 20)
        {
            StartCoroutine(returntodefaultempty());
        }
    }
    public void event3void()
    {
        //dog event
        mainSprite.sprite = DogEvent2;
        eventpicker = 0;
        event3.SetActive(false);
        eventhappening = false;
        if (BeerMeter >= 60)
        {
            StartCoroutine(returntodefaultFull());
        }
        else if (BeerMeter >= 20)
        {
            StartCoroutine(returntodefaultMid());
        }
        else if (BeerMeter <= 20)
        {
            StartCoroutine(returntodefaultempty());
        }
    }
    public void event4void()
    {
        mainsong.mute = false;
        demonsfx.mute = true;
        thecreature.SetActive(false);
        //creature event
        eventpicker = 0;
        event4.SetActive(false);
        eventhappening = false;
    }
    public void event5void()
    {
        mainSprite.sprite = sonEvent2;
        //son event
        eventpicker = 0;
        event5.SetActive(false);
        eventhappening = false;
        if (BeerMeter >= 60)
        {
            StartCoroutine(returntodefaultFull());
        }
        else if (BeerMeter >= 20)
        {
            StartCoroutine(returntodefaultMid());
        }
        else if (BeerMeter <= 20)
        {
            StartCoroutine(returntodefaultempty());
        }
    }
    public void moneydisplay()
    {
        Moneydisplayer.text = "Money: $" + money.ToString("0");
    }
    public void startgame()
    {
        MenuCanvas.SetActive(false);
        EndScreen.SetActive(false);
        MainGameCanvas.SetActive(true);
        gamerunning = true;
        mainsong.Stop();
        mainsong.Play();
        menumusic.Stop();
        timerstarter = true;
        timeleft_ = starttime;
        BeerMeter = 100f;
        Score = 0;
        mainSprite.sprite = drinkLowFull;
        stockflip = Random.Range(0, 2);

    }
    public void Resume()
    {
        MainGameCanvas.SetActive(true);
        pausemenu.SetActive(false);
        gamerunning = true;
        mainsong.Play();
        menumusic.Stop();

    }
    public void PauseGame()
    {
        if (Input.GetKeyDown("escape") && gamerunning == true)
        {
            menumusic.Play();
            MainGameCanvas.SetActive(false);
            pausemenu.SetActive(true);
            gamerunning = false;
            mainsong.Pause();
        }
    }
    public void starttimer()
    {

        if (timerstarter == true && gamerunning == true)
        {
            if (timeleft_ > 0)
            {
                timeleft_ -= Time.deltaTime;
                timertext.text = timeleft_.ToString("0.00");

            }
            else
            {
                //game ends
                if (stockflip <= 0 && stockbool == true)
                {
                    scoremultiplier -= Random.Range(1,3);
                }
                else if (stockflip >= 1 && stockbool == true)
                {
                    scoremultiplier += Random.Range(1,3);
                }
                event1.SetActive(false); 
                event2.SetActive(false); 
                event3.SetActive(false); 
                event4.SetActive(false); 
                event5.SetActive(false);
                eventhappening = false;
                eventpicker = 0;
                
                MainGameCanvas.SetActive(false);
                EndScreen.SetActive(true);
                menumusic.Play(); 
                cashloader = Score;
                cashloader *= scoremultiplier;
                money += cashloader;
                mainsong.Stop();
                gamerunning = false;
                finalscoredisplay.text = "Score: " + Score.ToString();
                Multiplierdisplay.text = "multiplier: X" + scoremultiplier.ToString();
                cashloaderdisplay.text =  "money earned: $" + cashloader.ToString();
                totalmoneydisplay.text = "total money: $" + money.ToString();
                mainSprite.sprite = drinkLowEmpty;
            }
        }
    }
    private IEnumerator returntodefaultFull()
    {

        yield return new WaitForSeconds(0.2f);
        if (eventhappening == false)
        {

            mainSprite.sprite = drinkLowFull;
        }
    }
    private IEnumerator returntodefaultMid()
    {
        yield return new WaitForSeconds(0.2f);
        if (eventhappening == false)
        {
            mainSprite.sprite = drinklowMid;
        }

    }
    private IEnumerator returntodefaultempty()
    {
        yield return new WaitForSeconds(0.2f);
        if (eventhappening == false)
        {
            mainSprite.sprite = drinkLowEmpty;
        }

    }
    public void Beerchugger()
    {
        if (money >= 5 && beerchuggerused == false)
        {
            PlayerPrefs.SetInt("beerchugger", 1);
            money -= 5;
            cash.Play();
        }
        else
        {
            cantbuy.Play();
        }
    }
    public void EuthianizeDog()
    {
        if (money >= 20 && dogkilledbool == false)
        {
            PlayerPrefs.SetInt("dogkilled", 1);
            money -= 20;
            cash.Play();
        }
        else
        {
            cantbuy.Play();
        }
    }
    public void assasinateNeighbor()
    {
        if (money >= 20 && neighborkilledbool == false)
        {
            PlayerPrefs.SetInt("neighborkilled", 1);
            money -= 20;
            cash.Play();
        }
        else
        {
            cantbuy.Play();
        }
    }
    public void sendmomtohome()
    {
        if (money >= 20 && sendmomhomebool == false)
        {
            PlayerPrefs.SetInt("sendmomhome", 1);
            money -= 20;
            cash.Play();
        }
        else
        {
            cantbuy.Play();
        }
    }
    public void Disownson()
    {
        if (money >= 20 && disownsonbool == false)
        {
            PlayerPrefs.SetInt("disownson", 1);
            money -= 20;
            cash.Play();
        }
        else
        {
            cantbuy.Play();
        }
    }
    public void TakeAntiPsychotics()
    {
        if (money >= 20 && antipsychoticsbool == false)
        {
            PlayerPrefs.SetInt("antipsychotics", 1);
            money -= 20;
            cash.Play();
        }
        else
        {
            cantbuy.Play();
        }
    }
    public void widerMouth()
    {
        if (money >= 10 && widermouthbool == false)
        {
            PlayerPrefs.SetInt("widermouth", 1);
            money -= 10;
            cash.Play();
        }
        else
        {
            cantbuy.Play();
        }
    }
    public void preformanceEnhancer()
    {
        if (money >= 20 && PEDbool == false)
        {
            PlayerPrefs.SetInt("PEDs", 1);
            money -= 20;
            cash.Play();
        }
        else
        {
            cantbuy.Play();
        }
    }
    public void drivepremium_()
    {
        if (money >= 30 && drivepremiumbool == false) 
        {
            PlayerPrefs.SetInt("drivepremium", 1);
            money -= 30;
            cash.Play();
        }
        else
        {
            cantbuy.Play();
        }
    }
    public void gigalightbeer()
    {
        if (money >= 30 && lightbeerbool == false)
        {
            PlayerPrefs.SetInt("lightbeer", 1);
            money -= 30;
            cash.Play();
        }
        else
        {
            cantbuy.Play();
        }
    }
    public void Investinstock()
    {
        if (money >= 40 && stockbool == false)
        {
            PlayerPrefs.SetInt("Stocks", 1);
            money -= 40;
            cash.Play();
        }
        else
        {
            cantbuy.Play();
        }
    }
  

    public void save()
    {
        PlayerPrefs.SetInt("money", money);
        Debug.Log("money saved");
    }
    public void Mainmenu()
    {
        mainSprite.sprite = drinkLowFull;
        EndScreen.SetActive(false);
        pausemenu.SetActive(false);
        MenuCanvas.SetActive(true);
        mainsong.Stop();
        menumusic.Play();
    }
    public void close()
    {
        Application.Quit();
    }
    public void gotopage1()
    {
        upgradepage1.SetActive(true);
        upgradepage2.SetActive(false);

    }
    public void gotopage2()
    {
        upgradepage2.SetActive(true);
        upgradepage1.SetActive(false);
    }
    public void Resetfile()
    {
        PlayerPrefs.DeleteAll();
    }
}
