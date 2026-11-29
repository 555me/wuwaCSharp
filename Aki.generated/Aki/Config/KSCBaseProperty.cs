using System.Reflection;
using CSharpScript.Core.Common;
using Google.FlatBuffers;

namespace Aki.Config;

[GeneratePropertyAccessMethod(false, false, "int")]
[Obfuscation]
public struct KSCBaseProperty : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int KscGameplayType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Lv
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LifeMax
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Life
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Sheild
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Atk
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Crit
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CritDamage
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 10000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Def
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageChangePhys
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageChangeElement1
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageChangeElement2
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageChangeElement3
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageChangeElement4
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageChangeElement5
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageChangeElement6
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageResistancePhys
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageResistanceElement1
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageResistanceElement2
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageResistanceElement3
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageResistanceElement4
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageResistanceElement5
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageResistanceElement6
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HealChange
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HealedChange
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageReducePhys
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageReduceElement1
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageReduceElement2
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageReduceElement3
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageReduceElement4
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageReduceElement5
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageReduceElement6
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int IgnoreDefRate
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int IgnoreDamageResistancePhys
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int IgnoreDamageResistanceElement1
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int IgnoreDamageResistanceElement2
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int IgnoreDamageResistanceElement3
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int IgnoreDamageResistanceElement4
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int IgnoreDamageResistanceElement5
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int IgnoreDamageResistanceElement6
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MoveSpeed
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return 200;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillCoolDown
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageAmplify1
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageAmplify2
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillCoolDownChangeMin
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return -5000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr120
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr121
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr122
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr123
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr124
	{
		get
		{
			int num = __p.__offset(104);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr125
	{
		get
		{
			int num = __p.__offset(106);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr126
	{
		get
		{
			int num = __p.__offset(108);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr127
	{
		get
		{
			int num = __p.__offset(110);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr128
	{
		get
		{
			int num = __p.__offset(112);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr129
	{
		get
		{
			int num = __p.__offset(114);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr130
	{
		get
		{
			int num = __p.__offset(116);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr131
	{
		get
		{
			int num = __p.__offset(118);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr132
	{
		get
		{
			int num = __p.__offset(120);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr133
	{
		get
		{
			int num = __p.__offset(122);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr134
	{
		get
		{
			int num = __p.__offset(124);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr135
	{
		get
		{
			int num = __p.__offset(126);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr136
	{
		get
		{
			int num = __p.__offset(128);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr137
	{
		get
		{
			int num = __p.__offset(130);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr138
	{
		get
		{
			int num = __p.__offset(132);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr139
	{
		get
		{
			int num = __p.__offset(134);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr140
	{
		get
		{
			int num = __p.__offset(136);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr141
	{
		get
		{
			int num = __p.__offset(138);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr142
	{
		get
		{
			int num = __p.__offset(140);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr143
	{
		get
		{
			int num = __p.__offset(142);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr144
	{
		get
		{
			int num = __p.__offset(144);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr145
	{
		get
		{
			int num = __p.__offset(146);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr146
	{
		get
		{
			int num = __p.__offset(148);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr147
	{
		get
		{
			int num = __p.__offset(150);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr148
	{
		get
		{
			int num = __p.__offset(152);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr149
	{
		get
		{
			int num = __p.__offset(154);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr150
	{
		get
		{
			int num = __p.__offset(156);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr151
	{
		get
		{
			int num = __p.__offset(158);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AttackSpeed
	{
		get
		{
			int num = __p.__offset(160);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static KSCBaseProperty GetRootAsKSCBaseProperty(ByteBuffer _bb)
	{
		return GetRootAsKSCBaseProperty(_bb, default);
	}

	public static KSCBaseProperty GetRootAsKSCBaseProperty(ByteBuffer _bb, KSCBaseProperty obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KSCBaseProperty __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public bool TryGetMember(string key, out int value)
	{
		switch (key)
		{
		case "Id":
			value = Id;
			return true;
		case "KscGameplayType":
			value = KscGameplayType;
			return true;
		case "Lv":
			value = Lv;
			return true;
		case "LifeMax":
			value = LifeMax;
			return true;
		case "Life":
			value = Life;
			return true;
		case "Sheild":
			value = Sheild;
			return true;
		case "Atk":
			value = Atk;
			return true;
		case "Crit":
			value = Crit;
			return true;
		case "CritDamage":
			value = CritDamage;
			return true;
		case "Def":
			value = Def;
			return true;
		case "DamageChangePhys":
			value = DamageChangePhys;
			return true;
		case "DamageChangeElement1":
			value = DamageChangeElement1;
			return true;
		case "DamageChangeElement2":
			value = DamageChangeElement2;
			return true;
		case "DamageChangeElement3":
			value = DamageChangeElement3;
			return true;
		case "DamageChangeElement4":
			value = DamageChangeElement4;
			return true;
		case "DamageChangeElement5":
			value = DamageChangeElement5;
			return true;
		case "DamageChangeElement6":
			value = DamageChangeElement6;
			return true;
		case "DamageResistancePhys":
			value = DamageResistancePhys;
			return true;
		case "DamageResistanceElement1":
			value = DamageResistanceElement1;
			return true;
		case "DamageResistanceElement2":
			value = DamageResistanceElement2;
			return true;
		case "DamageResistanceElement3":
			value = DamageResistanceElement3;
			return true;
		case "DamageResistanceElement4":
			value = DamageResistanceElement4;
			return true;
		case "DamageResistanceElement5":
			value = DamageResistanceElement5;
			return true;
		case "DamageResistanceElement6":
			value = DamageResistanceElement6;
			return true;
		case "HealChange":
			value = HealChange;
			return true;
		case "HealedChange":
			value = HealedChange;
			return true;
		case "DamageReducePhys":
			value = DamageReducePhys;
			return true;
		case "DamageReduceElement1":
			value = DamageReduceElement1;
			return true;
		case "DamageReduceElement2":
			value = DamageReduceElement2;
			return true;
		case "DamageReduceElement3":
			value = DamageReduceElement3;
			return true;
		case "DamageReduceElement4":
			value = DamageReduceElement4;
			return true;
		case "DamageReduceElement5":
			value = DamageReduceElement5;
			return true;
		case "DamageReduceElement6":
			value = DamageReduceElement6;
			return true;
		case "IgnoreDefRate":
			value = IgnoreDefRate;
			return true;
		case "IgnoreDamageResistancePhys":
			value = IgnoreDamageResistancePhys;
			return true;
		case "IgnoreDamageResistanceElement1":
			value = IgnoreDamageResistanceElement1;
			return true;
		case "IgnoreDamageResistanceElement2":
			value = IgnoreDamageResistanceElement2;
			return true;
		case "IgnoreDamageResistanceElement3":
			value = IgnoreDamageResistanceElement3;
			return true;
		case "IgnoreDamageResistanceElement4":
			value = IgnoreDamageResistanceElement4;
			return true;
		case "IgnoreDamageResistanceElement5":
			value = IgnoreDamageResistanceElement5;
			return true;
		case "IgnoreDamageResistanceElement6":
			value = IgnoreDamageResistanceElement6;
			return true;
		case "MoveSpeed":
			value = MoveSpeed;
			return true;
		case "SkillCoolDown":
			value = SkillCoolDown;
			return true;
		case "DamageAmplify1":
			value = DamageAmplify1;
			return true;
		case "DamageAmplify2":
			value = DamageAmplify2;
			return true;
		case "SkillCoolDownChangeMin":
			value = SkillCoolDownChangeMin;
			return true;
		case "Attr120":
			value = Attr120;
			return true;
		case "Attr121":
			value = Attr121;
			return true;
		case "Attr122":
			value = Attr122;
			return true;
		case "Attr123":
			value = Attr123;
			return true;
		case "Attr124":
			value = Attr124;
			return true;
		case "Attr125":
			value = Attr125;
			return true;
		case "Attr126":
			value = Attr126;
			return true;
		case "Attr127":
			value = Attr127;
			return true;
		case "Attr128":
			value = Attr128;
			return true;
		case "Attr129":
			value = Attr129;
			return true;
		case "Attr130":
			value = Attr130;
			return true;
		case "Attr131":
			value = Attr131;
			return true;
		case "Attr132":
			value = Attr132;
			return true;
		case "Attr133":
			value = Attr133;
			return true;
		case "Attr134":
			value = Attr134;
			return true;
		case "Attr135":
			value = Attr135;
			return true;
		case "Attr136":
			value = Attr136;
			return true;
		case "Attr137":
			value = Attr137;
			return true;
		case "Attr138":
			value = Attr138;
			return true;
		case "Attr139":
			value = Attr139;
			return true;
		case "Attr140":
			value = Attr140;
			return true;
		case "Attr141":
			value = Attr141;
			return true;
		case "Attr142":
			value = Attr142;
			return true;
		case "Attr143":
			value = Attr143;
			return true;
		case "Attr144":
			value = Attr144;
			return true;
		case "Attr145":
			value = Attr145;
			return true;
		case "Attr146":
			value = Attr146;
			return true;
		case "Attr147":
			value = Attr147;
			return true;
		case "Attr148":
			value = Attr148;
			return true;
		case "Attr149":
			value = Attr149;
			return true;
		case "Attr150":
			value = Attr150;
			return true;
		case "Attr151":
			value = Attr151;
			return true;
		case "AttackSpeed":
			value = AttackSpeed;
			return true;
		default:
			value = 0;
			return false;
		}
	}
}
