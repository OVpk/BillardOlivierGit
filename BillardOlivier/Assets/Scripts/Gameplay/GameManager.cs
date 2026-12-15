using System;
using CustomPhysics2D;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private Ball ballPrefab;
    [SerializeField] private Pocket pocketPrefab;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private InputActionReference shootAction;
    [SerializeField] private float shootForce = 10f;

    private Vector3 targetedDirection => Camera.main.transform.forward;
    private Ball whiteBall;
    
    private bool IsRedTurn = true;
    private int RedBallCount = 0;
    private int YellowBallCount = 0;
    
    private bool isGameFinished = false;
    
    private Vector3 whiteBallStartPos;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    
    private void OnEnable()
    {
        if (shootAction != null)
        {
            shootAction.action.Enable();
            shootAction.action.performed += HandleShoot;
        }
    }
    
    private void OnDisable()
    {
        if (shootAction != null)
        {
            shootAction.action.performed -= HandleShoot;
            shootAction.action.Disable();
        }
    }
    
    private void Start()
    {
        InitGame();
    }
    
    private void HandleShoot(InputAction.CallbackContext context)
    {
        if (isGameFinished || whiteBall == null) return;

        if (whiteBall.IsMoving) return;
        
        whiteBall.Shoot(targetedDirection, shootForce);
        ChangeTurn();
    }
    
    private void ChangeTurn() => IsRedTurn = !IsRedTurn;
    
    public void HandleBallPocketed(Ball ball)
    {
        switch (ball.Type)
        {
            case BallType.Red : RedBallCount -= 1; break;
            case BallType.Yellow : YellowBallCount -= 1; break;
            case BallType.Black : BlackBallPocketed(); break;
            case BallType.White : ball.ReplaceAt(whiteBallStartPos); break;
        }
    }

    private void BlackBallPocketed()
    {
        if (IsRedTurn)
        {
            if (RedBallCount == 0)
                Debug.Log("Red Win");
            else
                Debug.Log("Red Loose - Black Ball pocketed too early");
        }
        else
        {
            if (YellowBallCount == 0)
                Debug.Log("Yellow Win");
            else
                Debug.Log("Yellow Loose - Black Ball pocketed too early");
        }

        isGameFinished = true;
    }

    #region InitGame
    
    // Placement des balles dans le triangle selon les regles officielles
    private static readonly BallType[][] TriangleRack =
    {
        new[] { BallType.Red },
        new[] { BallType.Yellow, BallType.Red },
        new[] { BallType.Red, BallType.Black, BallType.Yellow },
        new[] { BallType.Yellow, BallType.Red, BallType.Yellow, BallType.Red },
        new[] { BallType.Red, BallType.Yellow, BallType.Yellow, BallType.Red, BallType.Yellow }
    };
    
    public void InitGame()
    {
        IsRedTurn = true;
        RedBallCount = 7;
        YellowBallCount = 7;
        isGameFinished = false;
        
        Vector2 tableSize = CustomPhysics2DSettings.CurrentSimulationSize;
        bool isZLonger = tableSize.y >= tableSize.x;
        
        float tableLength = isZLonger ? tableSize.y : tableSize.x;
        float tableWidth = isZLonger ? tableSize.x : tableSize.y;
        Vector3 forward = isZLonger ? Vector3.forward : Vector3.right;
        Vector3 right = isZLonger ? Vector3.right : Vector3.back;
        float spawnY = ballPrefab.transform.position.y;
        
        // Bille blanche = 1/4 de la longueur côté opposé au triangle
        whiteBallStartPos = (-forward * (tableLength * 0.25f)) + (Vector3.up * spawnY);
        whiteBall = Instantiate(ballPrefab, whiteBallStartPos, Quaternion.identity);
        whiteBall.InitBall(BallType.White, whiteBallStartPos);
        
        if (cameraController != null)
            cameraController.target = whiteBall.transform;
        
        // Triangle de 15 billes (7 jaunes, 7 rouges, 1 blanche) et la pointe à 3/4 de la longueur de la table
        float ballDiameter = ballPrefab.transform.localScale.x * 1.01f;
        float rowSpacing = ballDiameter * Mathf.Sqrt(3f) * 0.5f;
        Vector3 apexPosition = (forward * (tableLength * 0.25f)) + (Vector3.up * spawnY);
        
        for (int row = 0; row < TriangleRack.Length; row++)
        {
            BallType[] rowBalls = TriangleRack[row];
            for (int col = 0; col < rowBalls.Length; col++)
            {
                float forwardOffset = row * rowSpacing;
                float lateralOffset = (col - row * 0.5f) * ballDiameter;
                
                Vector3 ballPos = apexPosition + (forward * forwardOffset) + (right * lateralOffset);
                
                Ball ball = Instantiate(ballPrefab, ballPos, Quaternion.identity);
                ball.InitBall(rowBalls[col], ballPos);
            }
        }
        
        // 6 trous
        if (pocketPrefab != null)
        {
            float halfLength = tableLength * 0.5f;
            float halfWidth = tableWidth * 0.5f;
            float pocketY = pocketPrefab.transform.position.y;
            
            float[] lengthOffsets = {-halfLength, 0f, halfLength};
            float[] widthOffsets = {-halfWidth, halfWidth};
            
            foreach (float forwardOffset in lengthOffsets)
            {
                foreach (float lateralOffset in widthOffsets)
                {
                    Vector3 pocketPos = (forward * forwardOffset) + (right * lateralOffset) + (Vector3.up * pocketY);
                    Pocket pocket = Instantiate(pocketPrefab, pocketPos, Quaternion.identity);
                    pocket.OnBallPocketed += HandleBallPocketed;
                }
            }
        }
    }
    
    #endregion
}
