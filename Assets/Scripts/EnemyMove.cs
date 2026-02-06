using BT;
using UnityEngine;

public interface IMovable
{
    public void Move();
}

public interface IAttackable
{
    public void Attack(Vector3 targetPos);
}

public class EnemyMove : MonoBehaviour, IMovable, IAttackable
{
    [SerializeField]
    private Environment environment;

    [SerializeField]
    private BTGraphDataContainer dc;

    [SerializeField]
    private float updateDegree = 20;


	private BT.BTData data;
    private BT.BTGraph graph;

    private int frame;

    private IMovable movable;

    private void Start()
    {
        data = new BT.BTData();
        data.transformList = environment.pointList;
        data.self = transform;

        graph = BT.BTGraphFactory.Load(dc);

        GameObject go = GameObject.Find("Player");
        if (go != null)
        {
            data.paramDict.Add("PlayerPos", "Player");
            data.transformList.Add(go.transform);
        }

        if (data.self.TryGetComponent<IMovable>(out IMovable moveScript))
        {
            movable = moveScript;
        }
    }

    public void Attack(Vector3 targetPos)
    {
        
    }

    public void Move()
    {
    
    }


    private void Update()
    {
        UpdateBT();
        UpdateBTAction();
    }

    private void UpdateBTAction()
    {
        if (data.runningAction != null)
        {
            data.runningAction.OnUpdate(data);
        }
    }

    private void UpdateBT()
    {
        if (frame % updateDegree == 0)
        {
            data.runningAction = null;
            graph.Reset();

            graph.Exec(data);
            frame = 1;
        }
        frame++;
    }
}
