public abstract class ChessboardPoint
{
	private int Id;

	private int SortIndex;

	private readonly Vector Location = Vector.Create();

	private readonly Rotator Rotator = Rotator.Create();

	private Rotator? BackwardRotator;

	public void Init(int id, Vector location, Rotator rotator, Rotator? backwardRotator, int sortIndex)
	{
		Id = id;
		SortIndex = sortIndex;
		Location.DeepCopy(location);
		Rotator.DeepCopy(rotator);
		if (backwardRotator != null)
		{
			BackwardRotator = Rotator.Create();
			BackwardRotator.DeepCopy(backwardRotator);
		}
	}

	public int GetId()
	{
		return Id;
	}

	public int GetSortIndex()
	{
		return SortIndex;
	}

	public virtual (Vector, Rotator) GetMoveLocationAndRotator(bool rotationIsForward = true)
	{
		return (Location, GetPointRotator(rotationIsForward));
	}

	public Vector GetPointLocation()
	{
		return Location;
	}

	public Rotator GetPointRotator(bool rotationIsForward = true)
	{
		if (rotationIsForward || BackwardRotator == null)
		{
			return Rotator;
		}
		return BackwardRotator;
	}

	public abstract void ItemEnter(ChessItem chessItem);

	public abstract void ItemLeave(ChessItem chessItem);

	public abstract void ChangeItemToMaxPriority(ChessItem chessItem);

	public abstract int ComparePriority(ChessItem a, ChessItem b);
}
