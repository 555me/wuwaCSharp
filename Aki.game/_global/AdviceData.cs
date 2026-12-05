using System;
using System.Collections.Generic;
using System.Text;
using Aki.Protocol;
using CSharpScript.Game.Module.Advice;

public class AdviceData
{
	private long? AdviceId;

	private int AreaId;

	private long UpVote;

	private List<AdviceContentData> AdviceContentData = new List<AdviceContentData>();

	private int ExpressionId;

	private long MotionId;

	private string ShowText = "";

	private string CurrentPackageLanguage = "";

	public void Phrase(PbAdvice data)
	{
		AdviceId = MathUtils.Instance.LongToBigInt(data.Id);
		AreaId = data.AreaId;
		PhraseUpDownData(data.UpVote);
		AdviceContentData = new List<AdviceContentData>();
		foreach (PbAdviceContent content in data.Contents)
		{
			AdviceContentData adviceContentData = new AdviceContentData();
			adviceContentData.Phrase(content);
			AdviceContentData.Add(adviceContentData);
		}
		PhraseContentInfo(AdviceContentData);
	}

	public void PhraseData(object adviceContent)
	{
		AdviceContentData = new List<AdviceContentData>();
		if (adviceContent is List<AdviceContentData> list)
		{
			foreach (AdviceContentData item in list)
			{
				AdviceContentData adviceContentData = new AdviceContentData();
				adviceContentData.PhraseData(item);
				AdviceContentData.Add(adviceContentData);
			}
		}
		else if (adviceContent is List<PbAdviceContent> list2)
		{
			foreach (PbAdviceContent item2 in list2)
			{
				AdviceContentData adviceContentData2 = new AdviceContentData();
				adviceContentData2.PhraseData(item2);
				AdviceContentData.Add(adviceContentData2);
			}
		}
		PhraseContentInfo(AdviceContentData);
	}

	public void PhraseUpDownData(long up)
	{
		UpVote = up;
	}

	public void PhraseContentInfo(List<AdviceContentData> adviceContent)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected I4, but got Unknown
		CurrentPackageLanguage = LanguageSystem.Instance.PackageLanguage;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (AdviceContentData item in adviceContent)
		{
			switch (item.GetType())
			{
			case (PbAdviceContentType)0L:
			{
				string[] array = AdviceConfig.Instance.GetAdviceSentenceText(item.GetId()).Split("{}");
				int num = 0;
				string[] array2 = array;
				foreach (string value in array2)
				{
					stringBuilder.Append(value);
					if (num == 0)
					{
						string adviceWordText = AdviceConfig.Instance.GetAdviceWordText(item.GetWord());
						stringBuilder.Append(adviceWordText);
					}
					num++;
				}
				break;
			}
			case (PbAdviceContentType)1L:
			{
				string adviceConjunctionText = AdviceConfig.Instance.GetAdviceConjunctionText(item.GetId());
				stringBuilder.Append(adviceConjunctionText);
				break;
			}
			case (PbAdviceContentType)2L:
				ExpressionId = item.GetId();
				break;
			case (PbAdviceContentType)3L:
				MotionId = item.GetId();
				break;
			}
		}
		ShowText = stringBuilder.ToString();
	}

	public void PhraseShowText(List<AdviceContentData> adviceContent, long lineIndex = 0L)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Invalid comparison between Unknown and I4
		CurrentPackageLanguage = LanguageSystem.Instance.PackageLanguage;
		StringBuilder stringBuilder = new StringBuilder();
		int count = adviceContent.Count;
		for (int i = 0; i < count; i++)
		{
			AdviceContentData adviceContentData = adviceContent[i];
			Nullable type = adviceContentData.GetType();
			if (type == (Nullable)0)
			{
				string[] array = AdviceConfig.Instance.GetAdviceSentenceText(adviceContentData.GetId()).Split("{}");
				int num = array.Length;
				for (int j = 0; j < num; j++)
				{
					stringBuilder.Append(array[j]);
					if (j == 0)
					{
						string text = "";
						if (adviceContentData.GetWord() > 0)
						{
							string adviceTemplateText = AdviceConfig.Instance.GetAdviceTemplateText();
							text = AdviceConfig.Instance.GetAdviceWordText(adviceContentData.GetWord());
							string value = adviceTemplateText.Replace("{0}", text);
							stringBuilder.Append(value);
						}
						else
						{
							text = ((lineIndex != 0L) ? AdviceConfig.Instance.GetAdviceCreateText(2) : AdviceConfig.Instance.GetAdviceCreateText(0));
							stringBuilder.Append(text);
						}
					}
				}
			}
			else if ((int)type.GetValueOrDefault() == 1)
			{
				string text2 = "";
				if (adviceContentData.GetId() > 0)
				{
					string adviceTemplateText2 = AdviceConfig.Instance.GetAdviceTemplateText();
					text2 = AdviceConfig.Instance.GetAdviceConjunctionText(adviceContentData.GetId());
					string value2 = adviceTemplateText2.Replace("{0}", text2);
					stringBuilder.Append(value2);
				}
				else
				{
					text2 = AdviceConfig.Instance.GetAdviceCreateText(1);
					stringBuilder.Append(text2);
				}
			}
		}
		ShowText = stringBuilder.ToString();
	}

	public string GetAdviceShowText()
	{
		if (CurrentPackageLanguage != LanguageSystem.Instance.PackageLanguage)
		{
			PhraseContentInfo(AdviceContentData);
		}
		return ShowText;
	}

	public long GetAdviceId()
	{
		return MathUtils.Instance.BigIntToLong(AdviceId.Value);
	}

	public long? GetAdviceBigId()
	{
		return AdviceId;
	}

	public int GetAreaId()
	{
		return AreaId;
	}

	public long GetVote()
	{
		long num = UpVote;
		if (num <= 0)
		{
			num = 0L;
		}
		else
		{
			int adviceLikeShowMax = AdviceConfig.Instance.GetAdviceLikeShowMax();
			if (num >= adviceLikeShowMax)
			{
				num = adviceLikeShowMax;
			}
		}
		return num;
	}

	public List<AdviceContentData> GetAdviceContentData()
	{
		return AdviceContentData;
	}

	public int GetAdviceExpressionId()
	{
		return ExpressionId;
	}

	public long GetAdviceMotionId()
	{
		return MotionId;
	}
}
