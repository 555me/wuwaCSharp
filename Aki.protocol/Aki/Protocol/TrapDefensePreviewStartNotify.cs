using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrapDefensePreviewStartNotify)]
public sealed class TrapDefensePreviewStartNotify : IMessage<TrapDefensePreviewStartNotify>, IMessage, IEquatable<TrapDefensePreviewStartNotify>, IDeepCloneable<TrapDefensePreviewStartNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsShopAppearFieldNumber = 10;

	private bool isShopAppear_;

	public const int MonsterEnhancedTipTextFieldNumber = 1;

	private static readonly string MonsterEnhancedTipTextDefaultValue = "";

	private string monsterEnhancedTipText_;

	public const int MonsterRoutesPreviewInfoFieldNumber = 7;

	private static readonly Codec<int, TrapDefenseMonsterPbGroup> _map_monsterRoutesPreviewInfo_codec = new Codec<int, TrapDefenseMonsterPbGroup>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<TrapDefenseMonsterPbGroup>(18u, TrapDefenseMonsterPbGroup.Parser), 58u);

	private readonly MapField<int, TrapDefenseMonsterPbGroup> monsterRoutesPreviewInfo_ = new MapField<int, TrapDefenseMonsterPbGroup>();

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

	public static TrapDefensePreviewStartNotify Create()
	{
		return new TrapDefensePreviewStartNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefensePreviewStartNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefensePreviewStartNotify(TrapDefensePreviewStartNotify other)
		: this()
	{
		isShopAppear_ = other.isShopAppear_;
		monsterEnhancedTipText_ = other.monsterEnhancedTipText_;
		monsterRoutesPreviewInfo_ = other.monsterRoutesPreviewInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefensePreviewStartNotify Clone()
	{
		return new TrapDefensePreviewStartNotify(this);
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
		return Equals(other as TrapDefensePreviewStartNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefensePreviewStartNotify other)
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
		if (HasMonsterEnhancedTipText)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(MonsterEnhancedTipText);
		}
		monsterRoutesPreviewInfo_.WriteTo(ref output, _map_monsterRoutesPreviewInfo_codec);
		if (IsShopAppear)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsShopAppear);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefensePreviewStartNotify other)
	{
		if (other != null)
		{
			if (other.IsShopAppear)
			{
				IsShopAppear = other.IsShopAppear;
			}
			if (other.HasMonsterEnhancedTipText)
			{
				MonsterEnhancedTipText = other.MonsterEnhancedTipText;
			}
			monsterRoutesPreviewInfo_.MergeFrom((IDictionary<int, TrapDefenseMonsterPbGroup>)other.monsterRoutesPreviewInfo_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 10u:
				MonsterEnhancedTipText = input.ReadString();
				break;
			case 58u:
				monsterRoutesPreviewInfo_.AddEntriesFrom(ref input, _map_monsterRoutesPreviewInfo_codec);
				break;
			case 80u:
				IsShopAppear = input.ReadBool();
				break;
			}
		}
	}
}
