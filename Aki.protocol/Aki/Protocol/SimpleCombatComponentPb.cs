using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SimpleCombatComponentPb : IMessage<SimpleCombatComponentPb>, IMessage, IEquatable<SimpleCombatComponentPb>, IDeepCloneable<SimpleCombatComponentPb>, IBufferMessage
{
	public enum MoveTypeOneofCase
	{
		None = 0,
		SplineMoveType = 7
	}

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SubTypeIdFieldNumber = 1;

	private int subTypeId_;

	public const int SplineConfigIdFieldNumber = 3;

	private static readonly int SplineConfigIdDefaultValue = 0;

	private int splineConfigId_;

	public const int BuffLayersFieldNumber = 4;

	private static readonly Codec<int, int> _map_buffLayers_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 34u);

	private readonly MapField<int, int> buffLayers_ = new MapField<int, int>();

	public const int AttributeMapFieldNumber = 5;

	private static readonly Codec<int, int> _map_attributeMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 42u);

	private readonly MapField<int, int> attributeMap_ = new MapField<int, int>();

	public const int LockedAttributeMapFieldNumber = 6;

	private static readonly Codec<int, int> _map_lockedAttributeMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 50u);

	private readonly MapField<int, int> lockedAttributeMap_ = new MapField<int, int>();

	public const int SplineMoveTypeFieldNumber = 7;

	private object moveType_;

	private MoveTypeOneofCase moveTypeCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubTypeId
	{
		get
		{
			return subTypeId_;
		}
		set
		{
			subTypeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SplineConfigId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return splineConfigId_;
			}
			return SplineConfigIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			splineConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSplineConfigId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> BuffLayers => buffLayers_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> AttributeMap => attributeMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> LockedAttributeMap => lockedAttributeMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatSplineMovePbType SplineMoveType
	{
		get
		{
			if (moveTypeCase_ != MoveTypeOneofCase.SplineMoveType)
			{
				return null;
			}
			return (SimpleCombatSplineMovePbType)moveType_;
		}
		set
		{
			moveType_ = value;
			moveTypeCase_ = ((value != null) ? MoveTypeOneofCase.SplineMoveType : MoveTypeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveTypeOneofCase MoveTypeCase => moveTypeCase_;

	public static SimpleCombatComponentPb Create()
	{
		return new SimpleCombatComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatComponentPb(SimpleCombatComponentPb other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		subTypeId_ = other.subTypeId_;
		splineConfigId_ = other.splineConfigId_;
		buffLayers_ = other.buffLayers_.Clone();
		attributeMap_ = other.attributeMap_.Clone();
		lockedAttributeMap_ = other.lockedAttributeMap_.Clone();
		if (other.MoveTypeCase == MoveTypeOneofCase.SplineMoveType)
		{
			SplineMoveType = other.SplineMoveType.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatComponentPb Clone()
	{
		return new SimpleCombatComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSplineConfigId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMoveType()
	{
		moveTypeCase_ = MoveTypeOneofCase.None;
		moveType_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SimpleCombatComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SimpleCombatComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SubTypeId != other.SubTypeId)
		{
			return false;
		}
		if (SplineConfigId != other.SplineConfigId)
		{
			return false;
		}
		if (!BuffLayers.Equals(other.BuffLayers))
		{
			return false;
		}
		if (!AttributeMap.Equals(other.AttributeMap))
		{
			return false;
		}
		if (!LockedAttributeMap.Equals(other.LockedAttributeMap))
		{
			return false;
		}
		if (!object.Equals(SplineMoveType, other.SplineMoveType))
		{
			return false;
		}
		if (MoveTypeCase != other.MoveTypeCase)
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
		if (SubTypeId != 0)
		{
			num ^= SubTypeId.GetHashCode();
		}
		if (HasSplineConfigId)
		{
			num ^= SplineConfigId.GetHashCode();
		}
		num ^= ((object)BuffLayers).GetHashCode();
		num ^= ((object)AttributeMap).GetHashCode();
		num ^= ((object)LockedAttributeMap).GetHashCode();
		if (moveTypeCase_ == MoveTypeOneofCase.SplineMoveType)
		{
			num ^= SplineMoveType.GetHashCode();
		}
		num ^= (int)moveTypeCase_;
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
		if (SubTypeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SubTypeId);
		}
		if (HasSplineConfigId)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SplineConfigId);
		}
		buffLayers_.WriteTo(ref output, _map_buffLayers_codec);
		attributeMap_.WriteTo(ref output, _map_attributeMap_codec);
		lockedAttributeMap_.WriteTo(ref output, _map_lockedAttributeMap_codec);
		if (moveTypeCase_ == MoveTypeOneofCase.SplineMoveType)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)SplineMoveType);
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
		if (SubTypeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubTypeId);
		}
		if (HasSplineConfigId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineConfigId);
		}
		num += buffLayers_.CalculateSize(_map_buffLayers_codec);
		num += attributeMap_.CalculateSize(_map_attributeMap_codec);
		num += lockedAttributeMap_.CalculateSize(_map_lockedAttributeMap_codec);
		if (moveTypeCase_ == MoveTypeOneofCase.SplineMoveType)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SplineMoveType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SimpleCombatComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SubTypeId != 0)
		{
			SubTypeId = other.SubTypeId;
		}
		if (other.HasSplineConfigId)
		{
			SplineConfigId = other.SplineConfigId;
		}
		buffLayers_.MergeFrom((IDictionary<int, int>)other.buffLayers_);
		attributeMap_.MergeFrom((IDictionary<int, int>)other.attributeMap_);
		lockedAttributeMap_.MergeFrom((IDictionary<int, int>)other.lockedAttributeMap_);
		if (other.MoveTypeCase == MoveTypeOneofCase.SplineMoveType)
		{
			if (SplineMoveType == null)
			{
				SplineMoveType = new SimpleCombatSplineMovePbType();
			}
			SplineMoveType.MergeFrom(other.SplineMoveType);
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
				SubTypeId = input.ReadInt32();
				break;
			case 24u:
				SplineConfigId = input.ReadInt32();
				break;
			case 34u:
				buffLayers_.AddEntriesFrom(ref input, _map_buffLayers_codec);
				break;
			case 42u:
				attributeMap_.AddEntriesFrom(ref input, _map_attributeMap_codec);
				break;
			case 50u:
				lockedAttributeMap_.AddEntriesFrom(ref input, _map_lockedAttributeMap_codec);
				break;
			case 58u:
			{
				SimpleCombatSplineMovePbType simpleCombatSplineMovePbType = new SimpleCombatSplineMovePbType();
				if (moveTypeCase_ == MoveTypeOneofCase.SplineMoveType)
				{
					simpleCombatSplineMovePbType.MergeFrom(SplineMoveType);
				}
				input.ReadMessage((IMessage)(object)simpleCombatSplineMovePbType);
				SplineMoveType = simpleCombatSplineMovePbType;
				break;
			}
			}
		}
	}
}
