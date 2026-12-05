using System;
using Aki.Protocol;

public class AdviceContentData
{
	private int Id;

	private int Word;

	private Nullable Type;

	public void Phrase(PbAdviceContent data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Id = data.Id;
		Word = data.Word;
		Type = data.Type;
	}

	public void PhraseData(object data)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (data is AdviceContentData adviceContentData)
		{
			Id = adviceContentData.Id;
			Word = adviceContentData.Word;
			Type = adviceContentData.Type;
			return;
		}
		PbAdviceContent val = (PbAdviceContent)((data is PbAdviceContent) ? data : null);
		if (val != null)
		{
			Id = val.Id;
			Word = val.Word;
			Type = val.Type;
		}
	}

	public void SetData(int id, int word, PbAdviceContentType type)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		Word = word;
		Type = type;
	}

	public int GetId()
	{
		return Id;
	}

	public int GetWord()
	{
		return Word;
	}

	public new Nullable GetType()
	{
		return Type;
	}

	public PbAdviceContent ConvertToPb()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		return new PbAdviceContent
		{
			Id = Id,
			Type = Type.Value,
			Word = Word
		};
	}
}
