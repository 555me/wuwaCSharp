public abstract class ObjectBase(int Id, int Index)
{
	public int Id = Id;

	public int Index = Index;

	public bool Valid => ObjectSystem.Instance.IsValid(this);
}
