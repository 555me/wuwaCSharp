using System;
using Aki.Config;

namespace CSharpScript.Game.LevelGamePlay.DigitalScreen;

[Model(0)]
public class DigitalScreenModel : ModelBase
{
	public int ExistTime;

	public string BackgroundPicture = "";

	public string LogoIcon = "";

	public float TextFactor;

	public float[] StartTimes = Array.Empty<float>();

	private float[] EndTimes = Array.Empty<float>();

	public float[] DelayTimes = Array.Empty<float>();

	public float[] DuringTimes = Array.Empty<float>();

	public int[] TextLength = Array.Empty<int>();

	public int[] Font = Array.Empty<int>();

	public int[] ContentPos = Array.Empty<int>();

	public float During;

	public string? Text = "";

	public int ViewType;

	public int Size;

	private static DigitalScreenModel? _Instance;

	public static DigitalScreenModel Instance => _Instance;

	public bool InitDigitalScreen(int index)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		StartTimes = Array.Empty<float>();
		EndTimes = Array.Empty<float>();
		DelayTimes = Array.Empty<float>();
		DuringTimes = Array.Empty<float>();
		TextLength = Array.Empty<int>();
		Font = Array.Empty<int>();
		ContentPos = Array.Empty<int>();
		During = 0f;
		Text = "";
		DigitalScreen value = ConfigDigitalScreenById.GetConfig(index, true).Value;
		ExistTime = value.ExistTime;
		TextFactor = value.TextFactor;
		BackgroundPicture = value.BackgroundPicture;
		LogoIcon = value.LogoIconPath;
		ViewType = value.Prefab;
		Span<int> textIdBytes = value.GetTextIdBytes();
		Size = textIdBytes.Length;
		Span<int> span = textIdBytes;
		for (int i = 0; i < span.Length; i++)
		{
			Nullable config = ConfigDigitalScreenTextById.GetConfig(span[i], true);
			float[] startTimes = StartTimes;
			int num = 0;
			float[] array = new float[1 + startTimes.Length];
			ReadOnlySpan<float> readOnlySpan = new ReadOnlySpan<float>(startTimes);
			readOnlySpan.CopyTo(new Span<float>(array).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			float[] array2 = array;
			int num2 = num;
			DigitalScreenText value2 = config.Value;
			array2[num2] = value2.ShowStartFrame;
			StartTimes = array;
			array = EndTimes;
			num = 0;
			startTimes = new float[1 + array.Length];
			readOnlySpan = new ReadOnlySpan<float>(array);
			readOnlySpan.CopyTo(new Span<float>(startTimes).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			float[] array3 = startTimes;
			int num3 = num;
			value2 = config.Value;
			array3[num3] = value2.ShowEndFrame;
			EndTimes = startTimes;
			value2 = config.Value;
			float showEndFrame = value2.ShowEndFrame;
			value2 = config.Value;
			float num4 = showEndFrame - value2.ShowStartFrame;
			During += ((num4 >= 0f) ? num4 : 1f);
			startTimes = DuringTimes;
			num = 0;
			array = new float[1 + startTimes.Length];
			readOnlySpan = new ReadOnlySpan<float>(startTimes);
			readOnlySpan.CopyTo(new Span<float>(array).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			array[num] = ((num4 >= 0f) ? num4 : 1f);
			DuringTimes = array;
			value2 = config.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.TextContentId, (string)null);
			Text += localTextNew;
			int num5 = ((localTextNew.Length == 0) ? 1 : localTextNew.Length);
			int[] textLength = TextLength;
			num = 0;
			int[] array4 = new int[1 + textLength.Length];
			ReadOnlySpan<int> readOnlySpan2 = new ReadOnlySpan<int>(textLength);
			readOnlySpan2.CopyTo(new Span<int>(array4).Slice(num, readOnlySpan2.Length));
			num += readOnlySpan2.Length;
			array4[num] = num5;
			TextLength = array4;
			value2 = config.Value;
			int num6;
			if (value2.FontSize != 0)
			{
				value2 = config.Value;
				num6 = value2.FontSize;
			}
			else
			{
				num6 = 12;
			}
			int num7 = num6;
			array4 = Font;
			num = 0;
			textLength = new int[1 + array4.Length];
			readOnlySpan2 = new ReadOnlySpan<int>(array4);
			readOnlySpan2.CopyTo(new Span<int>(textLength).Slice(num, readOnlySpan2.Length));
			num += readOnlySpan2.Length;
			textLength[num] = num7;
			Font = textLength;
			textLength = ContentPos;
			num = 0;
			array4 = new int[1 + textLength.Length];
			readOnlySpan2 = new ReadOnlySpan<int>(textLength);
			readOnlySpan2.CopyTo(new Span<int>(array4).Slice(num, readOnlySpan2.Length));
			num += readOnlySpan2.Length;
			int[] array5 = array4;
			int num8 = num;
			value2 = config.Value;
			array5[num8] = value2.Alignment;
			ContentPos = array4;
		}
		for (int j = 0; j < StartTimes.Length - 1; j++)
		{
			if (EndTimes[j] < StartTimes[j + 1])
			{
				float[] array = DelayTimes;
				int i = 0;
				float[] startTimes = new float[1 + array.Length];
				ReadOnlySpan<float> readOnlySpan = new ReadOnlySpan<float>(array);
				readOnlySpan.CopyTo(new Span<float>(startTimes).Slice(i, readOnlySpan.Length));
				i += readOnlySpan.Length;
				startTimes[i] = StartTimes[j + 1] - EndTimes[j];
				DelayTimes = startTimes;
			}
			else
			{
				float[] startTimes = DelayTimes;
				int i = 0;
				float[] array = new float[1 + startTimes.Length];
				ReadOnlySpan<float> readOnlySpan = new ReadOnlySpan<float>(startTimes);
				readOnlySpan.CopyTo(new Span<float>(array).Slice(i, readOnlySpan.Length));
				i += readOnlySpan.Length;
				array[i] = 0f;
				DelayTimes = array;
			}
		}
		return true;
	}

	public Nullable GetDataConfig(int index)
	{
		return ConfigDigitalScreenById.GetConfig(index, true);
	}

	public static DigitalScreenModel GetOrCreateInstance()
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
		_Instance = new DigitalScreenModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DigitalScreenModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
