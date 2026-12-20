using System.Collections.Generic;

public static class CommonDefine
{
	public enum ETimeType
	{
		Second,
		Minute,
		Hour,
		Day
	}

	public interface IRemainTime
	{
		int TimeValue { get; set; }

		double RemainingTime { get; set; }

		string TextId { get; set; }
	}

	public class RemainTime : IRemainTime
	{
		public int TimeValue { get; set; }

		public double RemainingTime { get; set; }

		public string TextId { get; set; }
	}

	public interface IPayShowCountDownRemainTime
	{
	}

	public class PayShowCountDownRemainTime<T> : IPayShowCountDownRemainTime
	{
		public T Value;
	}

	public interface ICountDown
	{
		string? CountDownText { get; set; }

		double RemainingTime { get; set; }
	}

	public class CountDown : ICountDown
	{
		public string? CountDownText { get; set; }

		public double RemainingTime { get; set; }
	}

	public enum ETimeTextType
	{
		TimeType1,
		TimeType2
	}

	public enum ESkillType
	{
		ExploreType = 1,
		BattleType
	}

	public enum EQualityIconType
	{
		BackgroundSprite,
		VerticalGradientSprite,
		TipsSprite,
		MediumItemGridQualitySpritePath,
		TypeAGridQualitySpritePath
	}

	public const int MILLIONSECOND_PER_SECOND = 1000;

	public const float SECOND_PER_MILLIONSECOND = 0.001f;

	public const int SECOND_PER_MINUTE = 60;

	public const int MINUTE_PER_HOUR = 60;

	public const int HOUR_PER_DAY = 24;

	public const int MINUTE_PER_DAY = 1440;

	public const int SECOND_PER_HOUR = 3600;

	public const int SECOND_PER_DAY = 86400;

	public const int DAY_PER_WEEK = 7;

	public const int DAY_PER_MONTH = 30;

	public const int MTOCM = 100;

	public const int PERCENTAGE_FACTOR = 100;

	public const string PACKAGE_LANGUAGE = "PackageLanguage";

	public const string CHS = "zh-Hans";

	public const string CHT = "zh-Hant";

	public const string CHINESE_ISO639_1 = "zh";

	public const string ENGLISH_ISO639_1 = "en";

	public const string JAPANESE_ISO639_1 = "ja";

	public const string KOREAN_ISO639_1 = "ko";

	public const string RUSSIA_ISO639_1 = "ru";

	public const string GERMANY_ISO639_1 = "de";

	public const string SPAIN_ISO639_1 = "es";

	public const string PORTUGAL_ISO639_1 = "pt";

	public const string INDONESIA_ISO639_1 = "id";

	public const string FRANCE_ISO639_1 = "fr";

	public const string VIETNAM_ISO639_1 = "vi";

	public const string THAILAND_ISO639_1 = "th";

	public const string CHS_AUDIO = "zh";

	public const string PUBLICATION_TYPE = "Publication";

	[StaticVariableRuleIgnore]
	public static readonly string[] AVAILABLE_LANGUAGES = new string[13]
	{
		"zh-Hans", "en", "ja", "ko", "ru", "zh-Hant", "de", "es", "pt", "id",
		"fr", "vi", "th"
	};

	public const int INVALID_VALUE = -1;

	public const int RATE_10000 = 10000;

	public const string MATERIAL_NOT_ENOUGHT_TEXT_PATTERN = "<color=#f55e66>{0}</color>/{1}";

	public const string MATERIAL_ENOUGHT_TEXT_PATTERN = "<color=#f7eba6>{0}</color>/{1}";

	public const string MATERIAL_NEED_SELECT_TEXT_PATTERN = "--/{0}";

	public const int INDEX_NONE = -1;

	public const int NEGATIVEONE = -1;

	public const int ZERO = 0;

	public const int ONE = 1;

	public const int TWO = 2;

	public const int THREE = 3;

	public const int FOUR = 4;

	public const int TWELVE = 12;

	public const int THIRTY_SIX = 36;

	public const int THOUSAND = 1000;

	public const int MILLION = 1000000;

	public const int BILLION = 1000000000;

	public const long TRILLION = 1000000000000L;

	public const int PATH_SPLIT_LENGTH = 3;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ETimeType, string> remainTimeTextId = new Dictionary<ETimeType, string>
	{
		{
			ETimeType.Day,
			"ShopDayText"
		},
		{
			ETimeType.Hour,
			"ShopHourText"
		},
		{
			ETimeType.Minute,
			"ShopMinuteText"
		},
		{
			ETimeType.Second,
			"ShopSecondText"
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ETimeType, string> remainTimeTextIdFormat2 = new Dictionary<ETimeType, string>
	{
		{
			ETimeType.Day,
			"ShopDayText"
		},
		{
			ETimeType.Hour,
			"ShopHourText2"
		},
		{
			ETimeType.Minute,
			"ShopMinuteText2"
		},
		{
			ETimeType.Second,
			"ShopSecondText"
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ETimeType, string> remainTimeTextIdFormat3 = new Dictionary<ETimeType, string>
	{
		{
			ETimeType.Day,
			"UnitTimeText_1"
		},
		{
			ETimeType.Hour,
			"UnitTimeText_2"
		},
		{
			ETimeType.Minute,
			"UnitTimeText_3"
		},
		{
			ETimeType.Second,
			"UnitTimeText_4"
		}
	};
}
