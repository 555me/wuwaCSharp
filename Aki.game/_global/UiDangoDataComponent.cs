public class UiDangoDataComponent : UiModelComponentBase
{
	private int DangoIdInternal;

	public int DangoId
	{
		get
		{
			return DangoIdInternal;
		}
		set
		{
			DangoIdInternal = value;
		}
	}
}
