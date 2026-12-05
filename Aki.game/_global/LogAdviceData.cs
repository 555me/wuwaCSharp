using Aki.Protocol;

public class LogAdviceData
{
	public int id;

	public int word;

	public PbAdviceContentType type;

	public void Phrase(AdviceContentData source)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		id = source.GetId();
		word = source.GetWord();
		type = source.GetType().Value;
	}
}
