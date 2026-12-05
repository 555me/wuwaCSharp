using System.Collections.Generic;

public class PlatformDefine
{
	private const string DualSenseWirelessController = "1356_3302";

	private const string DualSenseEdgeWirelessController = "1356_3570";

	private const string DualShock4_Cuhzct1x = "1356_1476";

	private const string DualShock4_Cuhzct2x = "1356_2508";

	private const string XboxController = "1118_2834";

	private const string XboxEliteSeriersController = "1118_2835";

	private const string XboxEliteSeries2Controller = "1118_2816";

	private const string XboxOneController2015 = "1118_733";

	private const string XboxOneWirelessController = "1118_736";

	private const string XboxOneEliteController = "1118_739";

	private const string XboxOneController = "1118_746";

	private const string XboxOneSController = "1118_765";

	private const string XboxWirelessAdapterForWindows = "1118_766";

	private const string BackboneOne = "13706_*";

	private const string NsPro = "1406_8201";

	private const string RazerDefault = "5426_*";

	private const string Razer_DualShock4 = "5426_4103";

	private const string RazerWolverineV2Pro = "5426_4112";

	public static readonly IReadOnlyDictionary<string, EInputControllerType> DeviceIdMap = new Dictionary<string, EInputControllerType>
	{
		["1356_3302"] = (EInputControllerType)3,
		["1356_3570"] = (EInputControllerType)3,
		["1356_1476"] = (EInputControllerType)3,
		["1356_2508"] = (EInputControllerType)3,
		["1118_2834"] = (EInputControllerType)2,
		["1118_2835"] = (EInputControllerType)2,
		["1118_2816"] = (EInputControllerType)2,
		["1118_733"] = (EInputControllerType)2,
		["1118_736"] = (EInputControllerType)2,
		["1118_739"] = (EInputControllerType)2,
		["1118_746"] = (EInputControllerType)2,
		["1118_765"] = (EInputControllerType)2,
		["1118_766"] = (EInputControllerType)2,
		["13706_*"] = (EInputControllerType)6,
		["1406_8201"] = (EInputControllerType)7,
		["5426_*"] = (EInputControllerType)2,
		["5426_4103"] = (EInputControllerType)3,
		["5426_4112"] = (EInputControllerType)4
	};
}
