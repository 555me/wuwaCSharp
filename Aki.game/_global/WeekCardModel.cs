using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class WeekCardModel : ModelBase
{
	private readonly Dictionary<int, WeekCardData> Cards = new Dictionary<int, WeekCardData>();

	private readonly Dictionary<EWeekCardKind, WeekCardViewModel> ViewModels = new Dictionary<EWeekCardKind, WeekCardViewModel>();

	private static WeekCardModel? _Instance;

	public static WeekCardModel Instance => _Instance;

	public void SetWeekCardInfos(IEnumerable<WeekCardInfo> infos)
	{
		foreach (WeekCardInfo info in infos)
		{
			Cards[info.WeekCardId] = new WeekCardData(info);
		}
		EventSystem.Instance.Emit(EEventName.ReceiveWeekCardDataEvent);
	}

	public WeekCardData? GetById(int weekCardId)
	{
		return Cards.GetValueOrDefault(weekCardId);
	}

	public IReadOnlyDictionary<int, WeekCardData> GetAll()
	{
		return Cards;
	}

	public bool AnyOpen()
	{
		foreach (WeekCardData value in Cards.Values)
		{
			if (value.GetWeekCardIsOpen())
			{
				return true;
			}
		}
		return false;
	}

	public EWeekCardKind Classify(int weekCardId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = WeekCardConfig.Instance.GetConfig(weekCardId);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			WeekCard valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.ShowType;
		}
		if (num != 2)
		{
			return EWeekCardKind.Normal;
		}
		return EWeekCardKind.NewPlayer;
	}

	public WeekCardData? GetDefaultByKind(EWeekCardKind kind)
	{
		foreach (WeekCardData value in Cards.Values)
		{
			if (Classify(value.WeekCardId) == kind)
			{
				return value;
			}
		}
		return null;
	}

	public WeekCardViewModel GetViewModel(EWeekCardKind kind)
	{
		if (!ViewModels.TryGetValue(kind, out WeekCardViewModel value))
		{
			value = new WeekCardViewModel(kind);
			ViewModels[kind] = value;
		}
		return value;
	}

	public static WeekCardModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new WeekCardModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeekCardModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
