using System;
using System.Text.RegularExpressions;
using Aki.Config;

public class FloroRanchTagData
{
	private int TagIdInternal;

	private Nullable TagConfig;

	private ITagDynamicParams? DynamicParams;

	public int TagId => TagIdInternal;

	public string Desc
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			if (!TagConfig.HasValue)
			{
				return "";
			}
			FloroRanchTag value = TagConfig.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
			if (string.IsNullOrEmpty(localTextNew))
			{
				return "";
			}
			value = TagConfig.Value;
			string input = StringUtils.Format(localTextNew, value.NameParam());
			FloroRanchTag config = TagConfig.Value;
			ITagDynamicParams parameters = DynamicParams;
			return Regex.Replace(input, "\\{[NnMmPp]\\}", (Match match) =>
			{
				switch (char.ToUpper(match.Value[1]))
				{
				case 'N':
					if (parameters == null)
					{
						return config.N;
					}
					return FloroRanchModel.Instance.GetCoinText(parameters.N);
				case 'M':
					if (parameters == null)
					{
						return config.M;
					}
					return FloroRanchModel.Instance.GetCoinText(parameters.M);
				default:
					if (parameters == null)
					{
						return config.P;
					}
					return FloroRanchModel.Instance.GetCoinText(parameters.P);
				}
			});
		}
	}

	public void SetTagId(int tagId)
	{
		if (tagId != TagIdInternal)
		{
			TagIdInternal = tagId;
			TagConfig = FloroRanchConfig.Instance.GetFloroRanchTagConfig(TagIdInternal);
			DynamicParams = null;
		}
	}

	public void SetDynamicParams(long n, long m, long p)
	{
		DynamicParams = new TagDynamicParams
		{
			N = n,
			M = m,
			P = p
		};
	}
}
