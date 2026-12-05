using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Utils;
using UnrealEngine;

public class CharacterCustomValueComponent : EntityComponent, IStaticVariableResetter
{
	private UDataTable? AssetDataTable;

	private readonly Dictionary<string, SCustomValueRecordRow> MapCustomValue = new Dictionary<string, SCustomValueRecordRow>();

	private static Dictionary<string, Func<TFormulaValue[], TFormulaValue>>? _builtinFormulaFunctions;

	private readonly Dictionary<string, TFormulaValue> Blackboard = new Dictionary<string, TFormulaValue>();

	private static Dictionary<string, Func<TFormulaValue[], TFormulaValue>> BuiltinFormulaFunctions => _builtinFormulaFunctions ?? throw new InvalidOperationException("BuiltinFormulaFunctions is not initialized.");

	public override bool NeedStartInternal => true;

	static CharacterCustomValueComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnStart()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UClassStackOnlyPtr val = ((UnrealUObject)((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>().Actor).GetClass();
		TSoftClassPtr<UObject> val2 = UKismetSystemLibrary.Conv_ClassToSoftClassReference(ref val);
		string characterResourcePath = UKismetSystemLibrary.Conv_SoftClassReferenceToString(ref val2);
		SCharacterFightInfo? characterFightInfo = WorldConfig.Instance.GetCharacterFightInfo(characterResourcePath);
		string text = ((characterFightInfo != null) ? ((FSoftObjectPtr)characterFightInfo.CustomParamTable).ToAssetPathName() : null);
		if (string.IsNullOrEmpty(text))
		{
			return true;
		}
		ResourceSystem.Instance.LoadAsync<UDataTable>(text, (Action<UDataTable, string>)OnLoadCustomValueFinish, 100, "js_undefined");
		OnStartBuiltinFunctions();
		return true;
	}

	private void OnLoadCustomValueFinish(UDataTable? asset, string path)
	{
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		if (asset == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.Owner);
			buffer[1] = ("Path", path);
			instance.Error((ELogModule)35, (ELogAuthor)21, "[自定义值]CDT_CharacterFightInfo中的路径配置的表路径找不到资源", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		AssetDataTable = asset;
		List<DataTableKeyRow<SCustomValueRecordRow>> list = new List<DataTableKeyRow<SCustomValueRecordRow>>();
		DataTableUtil.GetDataTableAllRowWithKeysFromTable<SCustomValueRecordRow>(AssetDataTable, list);
		foreach (DataTableKeyRow<SCustomValueRecordRow> item in list)
		{
			string key = item.Key;
			if (string.IsNullOrEmpty(key))
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "[自定义值]配置错误 key是空的", new ReadOnlySpan<(string, object)>(("Actor", (object)((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.Owner)));
				continue;
			}
			SCustomValueRecordRow value = item.Value;
			if ((UnrealScriptStructProxy)(object)value == (UnrealScriptStructProxy)null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Key", key);
				buffer2[1] = ("Actor", ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.Owner);
				instance2.Error((ELogModule)35, (ELogAuthor)21, "[自定义值]配置错误 value是空的", (ReadOnlySpan<(string, object)>)buffer2);
				continue;
			}
			MapCustomValue[key] = value;
			if (value.NumSource == TEnumAsByte<ECustomValueSourceNum>.op_Implicit(ECustomValueSourceNum.固定值) && value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.数字))
			{
				Blackboard[key] = TFormulaValue.FromDouble(value.NumberValue.Get(0));
			}
			else if (value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.固定值) && value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.向量))
			{
				Blackboard[key] = TFormulaValue.FromVector(Vector.Create((IVector)(object)value.VectorValue.Get(0)));
			}
			else if (value.RotSource == TEnumAsByte<ECustomValueSourceRotator>.op_Implicit(ECustomValueSourceRotator.固定值) && value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.旋转))
			{
				Blackboard[key] = TFormulaValue.FromRotator(Rotator.Create((IRotator)(object)value.RotatorValue.Get(0)));
			}
		}
	}

	private void OnStartBuiltinFunctions()
	{
		if (BuiltinFormulaFunctions.Count > 0)
		{
			return;
		}
		BuiltinFormulaFunctions["MClamp"] = (TFormulaValue[] args) =>
		{
			double num = (double)args[0];
			double num2 = (double)args[1];
			double num3 = (double)args[2];
			return TFormulaValue.FromDouble(MathUtils.Instance.Clamp(num, num2, num3));
		};
		BuiltinFormulaFunctions["MMax"] = (TFormulaValue[] args) =>
		{
			if (args.Length == 0)
			{
				return TFormulaValue.FromDouble(0.0);
			}
			double num = (double)args[0];
			for (int i = 1; i < args.Length; i++)
			{
				double num2 = (double)args[i];
				if (num2 > num)
				{
					num = num2;
				}
			}
			return TFormulaValue.FromDouble(num);
		};
		BuiltinFormulaFunctions["MMin"] = (TFormulaValue[] args) =>
		{
			if (args.Length == 0)
			{
				return TFormulaValue.FromDouble(0.0);
			}
			double num = (double)args[0];
			for (int i = 1; i < args.Length; i++)
			{
				double num2 = (double)args[i];
				if (num2 < num)
				{
					num = num2;
				}
			}
			return TFormulaValue.FromDouble(num);
		};
		BuiltinFormulaFunctions["VAdd"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Vector val2 = Vector.Create();
			if (args[1].TryGetVector(out Vector value) && value != null)
			{
				val.Addition(value, val2);
			}
			else
			{
				val.Addition((double)args[1], val2);
			}
			return TFormulaValue.FromVector(val2);
		};
		BuiltinFormulaFunctions["VSub"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Vector val2 = Vector.Create();
			if (args[1].TryGetVector(out Vector value) && value != null)
			{
				val.Subtraction(value, val2);
			}
			else
			{
				val.Subtraction((double)args[1], val2);
			}
			return TFormulaValue.FromVector(val2);
		};
		BuiltinFormulaFunctions["VMulti"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Vector val2 = Vector.Create();
			if (args[1].TryGetVector(out Vector value) && value != null)
			{
				val.Multiply(value, val2);
			}
			else
			{
				val.Multiply((double)args[1], val2);
			}
			return TFormulaValue.FromVector(val2);
		};
		BuiltinFormulaFunctions["VDiv"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Vector val2 = Vector.Create();
			if (args[1].TryGetVector(out Vector value) && value != null)
			{
				val.Division(value, val2);
			}
			else
			{
				val.Division((double)args[1], val2);
			}
			return TFormulaValue.FromVector(val2);
		};
		BuiltinFormulaFunctions["VDotProduct"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Vector val2 = (Vector)args[1];
			return TFormulaValue.FromDouble(Vector.DotProduct(val, val2));
		};
		BuiltinFormulaFunctions["VCrossProduct"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Vector val2 = (Vector)args[1];
			Vector val3 = Vector.Create();
			Vector.CrossProduct(val, val2, val3);
			return TFormulaValue.FromVector(val3);
		};
		BuiltinFormulaFunctions["VNormal"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Vector val2 = Vector.Create();
			val.GetSafeNormal(val2, 9.99999993922529E-09);
			return TFormulaValue.FromVector(val2);
		};
		BuiltinFormulaFunctions["VDist"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Vector val2 = (Vector)args[1];
			return TFormulaValue.FromDouble(Vector.Dist(val, val2));
		};
		BuiltinFormulaFunctions["VDistXY"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Vector val2 = (Vector)args[1];
			return TFormulaValue.FromDouble(Vector.DistXY(val, val2));
		};
		BuiltinFormulaFunctions["VDistSquared"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Vector val2 = (Vector)args[1];
			return TFormulaValue.FromDouble(Vector.DistSquared(val, val2));
		};
		BuiltinFormulaFunctions["VDistSquaredXY"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Vector val2 = (Vector)args[1];
			return TFormulaValue.FromDouble(Vector.DistSquaredXY(val, val2));
		};
		BuiltinFormulaFunctions["VGetClampedToSize"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			double num = (double)args[1];
			double num2 = (double)args[2];
			Vector val2 = Vector.Create();
			val.GetClampedToSize(num, num2, val2);
			return TFormulaValue.FromVector(val2);
		};
		BuiltinFormulaFunctions["VGetClampedToSize2D"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			double num = (double)args[1];
			double num2 = (double)args[2];
			Vector val2 = Vector.Create();
			val.GetClampedToSize2D(num, num2, val2);
			return TFormulaValue.FromVector(val2);
		};
		BuiltinFormulaFunctions["VMax"] = (TFormulaValue[] args) => TFormulaValue.FromDouble(((Vector)args[0]).GetMax());
		BuiltinFormulaFunctions["VMin"] = (TFormulaValue[] args) => TFormulaValue.FromDouble(((Vector)args[0]).GetMin());
		BuiltinFormulaFunctions["VAbsMax"] = (TFormulaValue[] args) => TFormulaValue.FromDouble(((Vector)args[0]).GetAbsMax());
		BuiltinFormulaFunctions["VAbsMin"] = (TFormulaValue[] args) => TFormulaValue.FromDouble(((Vector)args[0]).GetAbsMin());
		BuiltinFormulaFunctions["VRotation"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			Rotator val2 = Rotator.Create();
			val.Rotation((IRotator)(object)val2);
			return TFormulaValue.FromRotator(val2);
		};
		BuiltinFormulaFunctions["VSetX"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			double x = (double)args[1];
			Vector val2 = Vector.Create((IVector)(object)val);
			val2.X = x;
			return TFormulaValue.FromVector(val2);
		};
		BuiltinFormulaFunctions["VSetY"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			double y = (double)args[1];
			Vector val2 = Vector.Create((IVector)(object)val);
			val2.Y = y;
			return TFormulaValue.FromVector(val2);
		};
		BuiltinFormulaFunctions["VSetZ"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			double z = (double)args[1];
			Vector val2 = Vector.Create((IVector)(object)val);
			val2.Z = z;
			return TFormulaValue.FromVector(val2);
		};
		BuiltinFormulaFunctions["VRotateAngleAxis"] = (TFormulaValue[] args) =>
		{
			Vector val = (Vector)args[0];
			double num = (double)args[1];
			Vector val2 = (Vector)args[2];
			Vector val3 = Vector.Create();
			val.RotateAngleAxis(num, val2, val3);
			return TFormulaValue.FromVector(val3);
		};
		BuiltinFormulaFunctions["RAdd"] = (TFormulaValue[] args) =>
		{
			Rotator val = (Rotator)args[0];
			Rotator val2 = (Rotator)args[1];
			Rotator val3 = Rotator.Create();
			val3.FromUeRotator(val);
			val3.AdditionEqual((IRotator)(object)val2);
			return TFormulaValue.FromRotator(val3);
		};
		BuiltinFormulaFunctions["RSub"] = (TFormulaValue[] args) =>
		{
			Rotator val = (Rotator)args[0];
			Rotator val2 = (Rotator)args[1];
			Rotator val3 = Rotator.Create();
			val3.FromUeRotator(val);
			val3.SubtractionEqual((IRotator)(object)val2);
			return TFormulaValue.FromRotator(val3);
		};
		BuiltinFormulaFunctions["RMulti"] = (TFormulaValue[] args) =>
		{
			Rotator val = (Rotator)args[0];
			float num = (float)(double)args[1];
			Rotator val2 = Rotator.Create();
			val2.FromUeRotator(val);
			val2.MultiplyEqual(num);
			return TFormulaValue.FromRotator(val2);
		};
		BuiltinFormulaFunctions["RVector"] = (TFormulaValue[] args) =>
		{
			Rotator val = (Rotator)args[0];
			Vector val2 = Vector.Create();
			val.Vector(val2);
			return TFormulaValue.FromVector(val2);
		};
		BuiltinFormulaFunctions["IsNull"] = (TFormulaValue[] args) =>
		{
			string key = (string)args[0];
			return TFormulaValue.FromBool(!Blackboard.ContainsKey(key) || Blackboard[key].IsNull);
		};
	}

	private Dictionary<string, TFormulaValue> BuildFormulaArgs()
	{
		Dictionary<string, TFormulaValue> dictionary = new Dictionary<string, TFormulaValue>();
		foreach (KeyValuePair<string, TFormulaValue> item in Blackboard)
		{
			if (!item.Value.IsNull)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		return dictionary;
	}

	public TFormulaValue GetBlackboard(string key, TFormulaValue defaultValue = default(TFormulaValue))
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.IsPlayInEditor)
		{
			if (!MapCustomValue.TryGetValue(key, out SCustomValueRecordRow value))
			{
				if (!defaultValue.IsNull)
				{
					return defaultValue;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Key", key);
				buffer[1] = ("Actor", ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.Owner);
				instance.Error((ELogModule)35, (ELogAuthor)21, "[自定义值]AN配置的key在DT表中找不到对应的行", (ReadOnlySpan<(string, object)>)buffer);
				return default;
			}
			if (value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.数字) && value.NumSource == TEnumAsByte<ECustomValueSourceNum>.op_Implicit(ECustomValueSourceNum.固定值))
			{
				return TFormulaValue.FromDouble(value.NumberValue.Get(0));
			}
			if (value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.向量) && value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.固定值))
			{
				return TFormulaValue.FromVector(Vector.Create((IVector)(object)value.VectorValue.Get(0)));
			}
			if (value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.旋转) && value.RotSource == TEnumAsByte<ECustomValueSourceRotator>.op_Implicit(ECustomValueSourceRotator.固定值))
			{
				return TFormulaValue.FromRotator(Rotator.Create((IRotator)(object)value.RotatorValue.Get(0)));
			}
		}
		if (Blackboard.TryGetValue(key, out var value2) && !value2.IsNull)
		{
			return value2;
		}
		if (!defaultValue.IsNull)
		{
			return defaultValue;
		}
		Log.Instance.Error((ELogModule)72, (ELogAuthor)21, "[自定义值]Blackboard值获取不到", new ReadOnlySpan<(string, object)>(("Key", (object)key)));
		return value2;
	}

	public void UpdateCustomValue(string key)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_090d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0944: Unknown result type (might be due to invalid IL or missing references)
		//IL_094a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		if (!MapCustomValue.TryGetValue(key, out SCustomValueRecordRow value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", key);
			buffer[1] = ("Actor", ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.Owner);
			instance.Error((ELogModule)35, (ELogAuthor)21, "[自定义值]AN配置的key在DT表中找不到对应的行", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		TFormulaValue value2 = default;
		if ((value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.数字) && value.NumSource == TEnumAsByte<ECustomValueSourceNum>.op_Implicit(ECustomValueSourceNum.固定值)) || (value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.向量) && value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.固定值)) || (value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.旋转) && value.RotSource == TEnumAsByte<ECustomValueSourceRotator>.op_Implicit(ECustomValueSourceRotator.固定值)))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Key", key);
			buffer2[1] = ("Actor", ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.Owner);
			instance2.Error((ELogModule)35, (ELogAuthor)21, "[自定义值]固定值不能更新值", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		if ((value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.数字) && value.NumSource == TEnumAsByte<ECustomValueSourceNum>.op_Implicit(ECustomValueSourceNum.表达式)) || (value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.向量) && value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.表达式)) || (value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.旋转) && value.RotSource == TEnumAsByte<ECustomValueSourceRotator>.op_Implicit(ECustomValueSourceRotator.表达式)))
		{
			int num = value.FormulaList.Num();
			for (int i = 0; i < num; i++)
			{
				SCustomValueFormula sCustomValueFormula = value.FormulaList.Get(i);
				bool flag = true;
				if (!StringUtils.IsEmpty(sCustomValueFormula.Condition))
				{
					Formula formula = new Formula(sCustomValueFormula.Condition).SetBuiltinFunctions(BuiltinFormulaFunctions);
					try
					{
						flag = (bool)formula.Evaluate(BuildFormulaArgs());
					}
					catch (Exception ex)
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
						buffer3[0] = ("Key", key);
						buffer3[1] = ("表达式序号", i);
						buffer3[2] = ("表达式", sCustomValueFormula.Condition);
						buffer3[3] = ("Value", ex.Message);
						instance3.Error((ELogModule)35, (ELogAuthor)21, "[自定义值]条件表达式计算出现异常", (ReadOnlySpan<(string, object)>)buffer3);
					}
					finally
					{
						formula.Dispose();
					}
				}
				if (!flag)
				{
					continue;
				}
				Formula formula2 = new Formula(sCustomValueFormula.Value).SetBuiltinFunctions(BuiltinFormulaFunctions);
				try
				{
					value2 = formula2.Evaluate(BuildFormulaArgs());
					if (value2.IsNull)
					{
						Log instance4 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
						buffer4[0] = ("Key", key);
						buffer4[1] = ("Actor", ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.Owner);
						instance4.Error((ELogModule)35, (ELogAuthor)21, "[自定义值]取值失败", (ReadOnlySpan<(string, object)>)buffer4);
						break;
					}
					Blackboard[key] = value2;
				}
				catch (Exception ex2)
				{
					Log instance5 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer5 = default;
					buffer5[0] = ("Key", key);
					buffer5[1] = ("表达式序号", i);
					buffer5[2] = ("表达式", sCustomValueFormula.Value);
					buffer5[3] = ("Value", ex2.Message);
					instance5.Error((ELogModule)35, (ELogAuthor)21, "[自定义值]表达式计算出现异常", (ReadOnlySpan<(string, object)>)buffer5);
				}
				finally
				{
					formula2.Dispose();
				}
				if (!sCustomValueFormula.IsContinueFormula)
				{
					break;
				}
			}
			return;
		}
		if (value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.向量))
		{
			if (value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.使用者位置))
			{
				value2 = TFormulaValue.FromVector(Vector.Create((IVector)(object)((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.ActorLocationProxy));
			}
			else if (value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.技能目标位置))
			{
				EntityHandle entityHandle = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>()?.SkillTarget;
				if (entityHandle == null || !entityHandle.Valid)
				{
					Blackboard[key] = default;
					return;
				}
				value2 = TFormulaValue.FromVector(Vector.Create((IVector)(object)((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>()?.ActorLocationProxy));
			}
			else if (value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.使用者朝技能目标标准向量))
			{
				EntityHandle entityHandle2 = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>()?.SkillTarget;
				if (entityHandle2 == null || !entityHandle2.Valid)
				{
					Blackboard[key] = default;
					return;
				}
				Vector actorLocationProxy = ((Entity)entityHandle2.Entity).GetComponent<BaseActorComponent>().ActorLocationProxy;
				Vector actorLocationProxy2 = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>().ActorLocationProxy;
				Vector val = Vector.Create();
				actorLocationProxy.Subtraction(actorLocationProxy2, val);
				val.Normalize(9.99999993922529E-09);
				value2 = TFormulaValue.FromVector(val);
			}
			else if (value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.使用者朝技能目标水平标准向量))
			{
				EntityHandle entityHandle3 = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>()?.SkillTarget;
				if (entityHandle3 == null || !entityHandle3.Valid)
				{
					Blackboard[key] = default;
					return;
				}
				Vector actorLocationProxy3 = ((Entity)entityHandle3.Entity).GetComponent<BaseActorComponent>().ActorLocationProxy;
				Vector actorLocationProxy4 = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>().ActorLocationProxy;
				Vector val2 = Vector.Create();
				actorLocationProxy3.Subtraction(actorLocationProxy4, val2);
				val2.Z = 0.0;
				val2.Normalize(9.99999993922529E-09);
				value2 = TFormulaValue.FromVector(val2);
			}
			else if (value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.使用者前向量))
			{
				Vector val3 = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.ActorForwardProxy;
				if (val3 != null)
				{
					value2 = TFormulaValue.FromVector(Vector.Create((IVector)(object)val3));
				}
			}
			else if (value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.使用者右向量))
			{
				Vector val4 = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.ActorRightProxy;
				if (val4 != null)
				{
					value2 = TFormulaValue.FromVector(Vector.Create((IVector)(object)val4));
				}
			}
			else if (value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.使用者上向量))
			{
				Vector val5 = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.ActorUpProxy;
				if (val5 != null)
				{
					value2 = TFormulaValue.FromVector(Vector.Create((IVector)(object)val5));
				}
			}
			else if (value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.技能目标前向量))
			{
				EntityHandle entityHandle4 = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>()?.SkillTarget;
				if (entityHandle4 == null || !entityHandle4.Valid)
				{
					Blackboard[key] = default;
					return;
				}
				Vector val6 = ((Entity)entityHandle4.Entity).GetComponent<BaseActorComponent>()?.ActorForwardProxy;
				if (val6 != null)
				{
					value2 = TFormulaValue.FromVector(Vector.Create((IVector)(object)val6));
				}
			}
			else if (value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.技能目标右向量))
			{
				EntityHandle entityHandle5 = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>()?.SkillTarget;
				if (entityHandle5 == null || !entityHandle5.Valid)
				{
					Blackboard[key] = default;
					return;
				}
				Vector val7 = ((Entity)entityHandle5.Entity).GetComponent<BaseActorComponent>()?.ActorRightProxy;
				if (val7 != null)
				{
					value2 = TFormulaValue.FromVector(Vector.Create((IVector)(object)val7));
				}
			}
			else if (value.VecSource == TEnumAsByte<ECustomValueSourceVector>.op_Implicit(ECustomValueSourceVector.技能目标上向量))
			{
				EntityHandle entityHandle6 = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>()?.SkillTarget;
				if (entityHandle6 == null || !entityHandle6.Valid)
				{
					Blackboard[key] = default;
					return;
				}
				Vector val8 = ((Entity)entityHandle6.Entity).GetComponent<BaseActorComponent>()?.ActorUpProxy;
				if (val8 != null)
				{
					value2 = TFormulaValue.FromVector(Vector.Create((IVector)(object)val8));
				}
			}
		}
		else if (value.ReturnType == TEnumAsByte<ECustomValueReturn>.op_Implicit(ECustomValueReturn.旋转))
		{
			if (value.RotSource == TEnumAsByte<ECustomValueSourceRotator>.op_Implicit(ECustomValueSourceRotator.使用者朝向))
			{
				value2 = TFormulaValue.FromRotator(Rotator.Create((IRotator)(object)((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.ActorRotationProxy));
			}
			else if (value.RotSource == TEnumAsByte<ECustomValueSourceRotator>.op_Implicit(ECustomValueSourceRotator.技能目标朝向))
			{
				EntityHandle entityHandle7 = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>()?.SkillTarget;
				if (entityHandle7 == null || !entityHandle7.Valid)
				{
					Blackboard[key] = default;
					return;
				}
				value2 = TFormulaValue.FromRotator(Rotator.Create((IRotator)(object)((Entity)entityHandle7.Entity).GetComponent<BaseActorComponent>()?.ActorRotationProxy));
			}
		}
		if (value2.IsNull)
		{
			Log instance6 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer6 = default;
			buffer6[0] = ("Key", key);
			buffer6[1] = ("Actor", ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.Owner);
			instance6.Error((ELogModule)35, (ELogAuthor)21, "[自定义值]取值失败", (ReadOnlySpan<(string, object)>)buffer6);
		}
		else
		{
			Blackboard[key] = value2;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_builtinFormulaFunctions = new Dictionary<string, Func<TFormulaValue[], TFormulaValue>>();
	}

	public static void ResetStaticDefaultValue()
	{
		_builtinFormulaFunctions = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterCustomValueComponent characterCustomValueComponent = (CharacterCustomValueComponent)(object)componentTemplate;
		if (characterCustomValueComponent.AssetDataTable == null)
		{
			AssetDataTable = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AssetDataTable), "AssetDataTable"))
		{
			return false;
		}
		if (characterCustomValueComponent.MapCustomValue != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MapCustomValue), "MapCustomValue"))
		{
			return false;
		}
		if (characterCustomValueComponent.Blackboard != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Blackboard), "Blackboard"))
		{
			return false;
		}
		return true;
	}
}
