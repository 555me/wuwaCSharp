using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrapDefenseSystemInfoNotify)]
public sealed class TrapDefenseSystemInfoNotify : IMessage<TrapDefenseSystemInfoNotify>, IMessage, IEquatable<TrapDefenseSystemInfoNotify>, IDeepCloneable<TrapDefenseSystemInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int VariableKeyNamesFieldNumber = 5;

	private static readonly Codec<string, string> _map_variableKeyNames_codec = new Codec<string, string>(FieldCodec.ForString(10u, ""), FieldCodec.ForString(18u, ""), 42u);

	private readonly MapField<string, string> variableKeyNames_ = new MapField<string, string>();

	public const int SlotsFieldNumber = 4;

	private static readonly FieldCodec<TrapDefenseSlot> _repeated_slots_codec = FieldCodec.ForMessage<TrapDefenseSlot>(34u, TrapDefenseSlot.Parser);

	private readonly RepeatedField<TrapDefenseSlot> slots_ = new RepeatedField<TrapDefenseSlot>();

	public const int AuxiliariesFieldNumber = 13;

	private static readonly FieldCodec<TrapDefenseAuxiliaryInfo> _repeated_auxiliaries_codec = FieldCodec.ForMessage<TrapDefenseAuxiliaryInfo>(106u, TrapDefenseAuxiliaryInfo.Parser);

	private readonly RepeatedField<TrapDefenseAuxiliaryInfo> auxiliaries_ = new RepeatedField<TrapDefenseAuxiliaryInfo>();

	public const int BuildingsFieldNumber = 15;

	private static readonly FieldCodec<TrapDefenseBuildingInfo> _repeated_buildings_codec = FieldCodec.ForMessage<TrapDefenseBuildingInfo>(122u, TrapDefenseBuildingInfo.Parser);

	private readonly RepeatedField<TrapDefenseBuildingInfo> buildings_ = new RepeatedField<TrapDefenseBuildingInfo>();

	public const int TechParamsFieldNumber = 14;

	private TrapDefenseTechParam techParams_;

	public const int ItemDatasFieldNumber = 8;

	private static readonly FieldCodec<TrapDefenseItemPbData> _repeated_itemDatas_codec = FieldCodec.ForMessage<TrapDefenseItemPbData>(66u, TrapDefenseItemPbData.Parser);

	private readonly RepeatedField<TrapDefenseItemPbData> itemDatas_ = new RepeatedField<TrapDefenseItemPbData>();

	public const int ChangedMiniMapFieldNumber = 9;

	private static readonly int ChangedMiniMapDefaultValue = 0;

	private int changedMiniMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, string> VariableKeyNames => variableKeyNames_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseSlot> Slots => slots_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseAuxiliaryInfo> Auxiliaries => auxiliaries_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseBuildingInfo> Buildings => buildings_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseTechParam TechParams
	{
		get
		{
			return techParams_;
		}
		set
		{
			techParams_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseItemPbData> ItemDatas => itemDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChangedMiniMap
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return changedMiniMap_;
			}
			return ChangedMiniMapDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			changedMiniMap_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasChangedMiniMap => (_hasBits0 & 1) != 0;

	public static TrapDefenseSystemInfoNotify Create()
	{
		return new TrapDefenseSystemInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSystemInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSystemInfoNotify(TrapDefenseSystemInfoNotify other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		variableKeyNames_ = other.variableKeyNames_.Clone();
		slots_ = other.slots_.Clone();
		auxiliaries_ = other.auxiliaries_.Clone();
		buildings_ = other.buildings_.Clone();
		techParams_ = ((other.techParams_ != null) ? other.techParams_.Clone() : null);
		itemDatas_ = other.itemDatas_.Clone();
		changedMiniMap_ = other.changedMiniMap_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSystemInfoNotify Clone()
	{
		return new TrapDefenseSystemInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearChangedMiniMap()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseSystemInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseSystemInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!VariableKeyNames.Equals(other.VariableKeyNames))
		{
			return false;
		}
		if (!slots_.Equals(other.slots_))
		{
			return false;
		}
		if (!auxiliaries_.Equals(other.auxiliaries_))
		{
			return false;
		}
		if (!buildings_.Equals(other.buildings_))
		{
			return false;
		}
		if (!object.Equals(TechParams, other.TechParams))
		{
			return false;
		}
		if (!itemDatas_.Equals(other.itemDatas_))
		{
			return false;
		}
		if (ChangedMiniMap != other.ChangedMiniMap)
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
		num ^= ((object)VariableKeyNames).GetHashCode();
		num ^= ((object)slots_).GetHashCode();
		num ^= ((object)auxiliaries_).GetHashCode();
		num ^= ((object)buildings_).GetHashCode();
		if (techParams_ != null)
		{
			num ^= TechParams.GetHashCode();
		}
		num ^= ((object)itemDatas_).GetHashCode();
		if (HasChangedMiniMap)
		{
			num ^= ChangedMiniMap.GetHashCode();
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
		slots_.WriteTo(ref output, _repeated_slots_codec);
		variableKeyNames_.WriteTo(ref output, _map_variableKeyNames_codec);
		itemDatas_.WriteTo(ref output, _repeated_itemDatas_codec);
		if (HasChangedMiniMap)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ChangedMiniMap);
		}
		auxiliaries_.WriteTo(ref output, _repeated_auxiliaries_codec);
		if (techParams_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)TechParams);
		}
		buildings_.WriteTo(ref output, _repeated_buildings_codec);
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
		num += variableKeyNames_.CalculateSize(_map_variableKeyNames_codec);
		num += slots_.CalculateSize(_repeated_slots_codec);
		num += auxiliaries_.CalculateSize(_repeated_auxiliaries_codec);
		num += buildings_.CalculateSize(_repeated_buildings_codec);
		if (techParams_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TechParams);
		}
		num += itemDatas_.CalculateSize(_repeated_itemDatas_codec);
		if (HasChangedMiniMap)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangedMiniMap);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseSystemInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		variableKeyNames_.MergeFrom((IDictionary<string, string>)other.variableKeyNames_);
		slots_.Add((IEnumerable<TrapDefenseSlot>)other.slots_);
		auxiliaries_.Add((IEnumerable<TrapDefenseAuxiliaryInfo>)other.auxiliaries_);
		buildings_.Add((IEnumerable<TrapDefenseBuildingInfo>)other.buildings_);
		if (other.techParams_ != null)
		{
			if (techParams_ == null)
			{
				TechParams = new TrapDefenseTechParam();
			}
			TechParams.MergeFrom(other.TechParams);
		}
		itemDatas_.Add((IEnumerable<TrapDefenseItemPbData>)other.itemDatas_);
		if (other.HasChangedMiniMap)
		{
			ChangedMiniMap = other.ChangedMiniMap;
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
			case 34u:
				slots_.AddEntriesFrom(ref input, _repeated_slots_codec);
				break;
			case 42u:
				variableKeyNames_.AddEntriesFrom(ref input, _map_variableKeyNames_codec);
				break;
			case 66u:
				itemDatas_.AddEntriesFrom(ref input, _repeated_itemDatas_codec);
				break;
			case 72u:
				ChangedMiniMap = input.ReadInt32();
				break;
			case 106u:
				auxiliaries_.AddEntriesFrom(ref input, _repeated_auxiliaries_codec);
				break;
			case 114u:
				if (techParams_ == null)
				{
					TechParams = new TrapDefenseTechParam();
				}
				input.ReadMessage((IMessage)(object)TechParams);
				break;
			case 122u:
				buildings_.AddEntriesFrom(ref input, _repeated_buildings_codec);
				break;
			}
		}
	}
}
