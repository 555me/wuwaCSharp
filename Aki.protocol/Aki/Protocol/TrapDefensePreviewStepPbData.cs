using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefensePreviewStepPbData : IMessage<TrapDefensePreviewStepPbData>, IMessage, IEquatable<TrapDefensePreviewStepPbData>, IDeepCloneable<TrapDefensePreviewStepPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsShopAppearFieldNumber = 1;

	private bool isShopAppear_;

	public const int MonsterEnhancedTipTextFieldNumber = 2;

	private static readonly string MonsterEnhancedTipTextDefaultValue = "";

	private string monsterEnhancedTipText_;

	public const int MonsterRoutesPreviewInfoFieldNumber = 3;

	private static readonly Codec<int, TrapDefenseMonsterPbGroup> _map_monsterRoutesPreviewInfo_codec = new Codec<int, TrapDefenseMonsterPbGroup>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<TrapDefenseMonsterPbGroup>(18u, TrapDefenseMonsterPbGroup.Parser), 26u);

	private readonly MapField<int, TrapDefenseMonsterPbGroup> monsterRoutesPreviewInfo_ = new MapField<int, TrapDefenseMonsterPbGroup>();

	public const int EndCountdownSecondFieldNumber = 4;

	private int endCountdownSecond_;

	public const int IsWarningPrepareStyleFieldNumber = 5;

	private bool isWarningPrepareStyle_;

	public const int ShopInfoFieldNumber = 6;

	private TrapDefenseShopPanelInfo shopInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsShopAppear
	{
		get
		{
			return isShopAppear_;
		}
		set
		{
			isShopAppear_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MonsterEnhancedTipText
	{
		get
		{
			return monsterEnhancedTipText_ ?? MonsterEnhancedTipTextDefaultValue;
		}
		set
		{
			monsterEnhancedTipText_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMonsterEnhancedTipText => monsterEnhancedTipText_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, TrapDefenseMonsterPbGroup> MonsterRoutesPreviewInfo => monsterRoutesPreviewInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EndCountdownSecond
	{
		get
		{
			return endCountdownSecond_;
		}
		set
		{
			endCountdownSecond_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsWarningPrepareStyle
	{
		get
		{
			return isWarningPrepareStyle_;
		}
		set
		{
			isWarningPrepareStyle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopPanelInfo ShopInfo
	{
		get
		{
			return shopInfo_;
		}
		set
		{
			shopInfo_ = value;
		}
	}

	public static TrapDefensePreviewStepPbData Create()
	{
		return new TrapDefensePreviewStepPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefensePreviewStepPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefensePreviewStepPbData(TrapDefensePreviewStepPbData other)
		: this()
	{
		isShopAppear_ = other.isShopAppear_;
		monsterEnhancedTipText_ = other.monsterEnhancedTipText_;
		monsterRoutesPreviewInfo_ = other.monsterRoutesPreviewInfo_.Clone();
		endCountdownSecond_ = other.endCountdownSecond_;
		isWarningPrepareStyle_ = other.isWarningPrepareStyle_;
		shopInfo_ = ((other.shopInfo_ != null) ? other.shopInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefensePreviewStepPbData Clone()
	{
		return new TrapDefensePreviewStepPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMonsterEnhancedTipText()
	{
		monsterEnhancedTipText_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefensePreviewStepPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefensePreviewStepPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsShopAppear != other.IsShopAppear)
		{
			return false;
		}
		if (MonsterEnhancedTipText != other.MonsterEnhancedTipText)
		{
			return false;
		}
		if (!MonsterRoutesPreviewInfo.Equals(other.MonsterRoutesPreviewInfo))
		{
			return false;
		}
		if (EndCountdownSecond != other.EndCountdownSecond)
		{
			return false;
		}
		if (IsWarningPrepareStyle != other.IsWarningPrepareStyle)
		{
			return false;
		}
		if (!object.Equals(ShopInfo, other.ShopInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsShopAppear)
		{
			num ^= IsShopAppear.GetHashCode();
		}
		if (HasMonsterEnhancedTipText)
		{
			num ^= MonsterEnhancedTipText.GetHashCode();
		}
		num ^= ((object)MonsterRoutesPreviewInfo).GetHashCode();
		if (EndCountdownSecond != 0)
		{
			num ^= EndCountdownSecond.GetHashCode();
		}
		if (IsWarningPrepareStyle)
		{
			num ^= IsWarningPrepareStyle.GetHashCode();
		}
		if (shopInfo_ != null)
		{
			num ^= ShopInfo.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (IsShopAppear)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsShopAppear);
		}
		if (HasMonsterEnhancedTipText)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(MonsterEnhancedTipText);
		}
		monsterRoutesPreviewInfo_.WriteTo(ref output, _map_monsterRoutesPreviewInfo_codec);
		if (EndCountdownSecond != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(EndCountdownSecond);
		}
		if (IsWarningPrepareStyle)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsWarningPrepareStyle);
		}
		if (shopInfo_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)ShopInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IsShopAppear)
		{
			num += 2;
		}
		if (HasMonsterEnhancedTipText)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MonsterEnhancedTipText);
		}
		num += monsterRoutesPreviewInfo_.CalculateSize(_map_monsterRoutesPreviewInfo_codec);
		if (EndCountdownSecond != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndCountdownSecond);
		}
		if (IsWarningPrepareStyle)
		{
			num += 2;
		}
		if (shopInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShopInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefensePreviewStepPbData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IsShopAppear)
		{
			IsShopAppear = other.IsShopAppear;
		}
		if (other.HasMonsterEnhancedTipText)
		{
			MonsterEnhancedTipText = other.MonsterEnhancedTipText;
		}
		monsterRoutesPreviewInfo_.MergeFrom((IDictionary<int, TrapDefenseMonsterPbGroup>)other.monsterRoutesPreviewInfo_);
		if (other.EndCountdownSecond != 0)
		{
			EndCountdownSecond = other.EndCountdownSecond;
		}
		if (other.IsWarningPrepareStyle)
		{
			IsWarningPrepareStyle = other.IsWarningPrepareStyle;
		}
		if (other.shopInfo_ != null)
		{
			if (shopInfo_ == null)
			{
				ShopInfo = new TrapDefenseShopPanelInfo();
			}
			ShopInfo.MergeFrom(other.ShopInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				IsShopAppear = input.ReadBool();
				break;
			case 18u:
				MonsterEnhancedTipText = input.ReadString();
				break;
			case 26u:
				monsterRoutesPreviewInfo_.AddEntriesFrom(ref input, _map_monsterRoutesPreviewInfo_codec);
				break;
			case 32u:
				EndCountdownSecond = input.ReadInt32();
				break;
			case 40u:
				IsWarningPrepareStyle = input.ReadBool();
				break;
			case 50u:
				if (shopInfo_ == null)
				{
					ShopInfo = new TrapDefenseShopPanelInfo();
				}
				input.ReadMessage((IMessage)(object)ShopInfo);
				break;
			}
		}
	}
}
