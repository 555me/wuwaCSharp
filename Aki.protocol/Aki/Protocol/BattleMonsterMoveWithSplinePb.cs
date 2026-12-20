using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BattleMonsterMoveWithSplinePb : IMessage<BattleMonsterMoveWithSplinePb>, IMessage, IEquatable<BattleMonsterMoveWithSplinePb>, IDeepCloneable<BattleMonsterMoveWithSplinePb>, IBufferMessage
{
	private static readonly MessageParser<BattleMonsterMoveWithSplinePb> _parser = new MessageParser<BattleMonsterMoveWithSplinePb>((Func<BattleMonsterMoveWithSplinePb>)(() => new BattleMonsterMoveWithSplinePb()));

	private UnknownFieldSet _unknownFields;

	public const int TargetEntityIdFieldNumber = 1;

	private int targetEntityId_;

	public const int SplineEntityIdFieldNumber = 2;

	private int splineEntityId_;

	public const int IsStrictFieldNumber = 3;

	private bool isStrict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BattleMonsterMoveWithSplinePb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetEntityId
	{
		get
		{
			return targetEntityId_;
		}
		set
		{
			targetEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SplineEntityId
	{
		get
		{
			return splineEntityId_;
		}
		set
		{
			splineEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsStrict
	{
		get
		{
			return isStrict_;
		}
		set
		{
			isStrict_ = value;
		}
	}

	public static BattleMonsterMoveWithSplinePb Create()
	{
		return new BattleMonsterMoveWithSplinePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleMonsterMoveWithSplinePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleMonsterMoveWithSplinePb(BattleMonsterMoveWithSplinePb other)
		: this()
	{
		targetEntityId_ = other.targetEntityId_;
		splineEntityId_ = other.splineEntityId_;
		isStrict_ = other.isStrict_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleMonsterMoveWithSplinePb Clone()
	{
		return new BattleMonsterMoveWithSplinePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattleMonsterMoveWithSplinePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleMonsterMoveWithSplinePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetEntityId != other.TargetEntityId)
		{
			return false;
		}
		if (SplineEntityId != other.SplineEntityId)
		{
			return false;
		}
		if (IsStrict != other.IsStrict)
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
		if (TargetEntityId != 0)
		{
			num ^= TargetEntityId.GetHashCode();
		}
		if (SplineEntityId != 0)
		{
			num ^= SplineEntityId.GetHashCode();
		}
		if (IsStrict)
		{
			num ^= IsStrict.GetHashCode();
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
		if (TargetEntityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TargetEntityId);
		}
		if (SplineEntityId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SplineEntityId);
		}
		if (IsStrict)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsStrict);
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
		if (TargetEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetEntityId);
		}
		if (SplineEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineEntityId);
		}
		if (IsStrict)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattleMonsterMoveWithSplinePb other)
	{
		if (other != null)
		{
			if (other.TargetEntityId != 0)
			{
				TargetEntityId = other.TargetEntityId;
			}
			if (other.SplineEntityId != 0)
			{
				SplineEntityId = other.SplineEntityId;
			}
			if (other.IsStrict)
			{
				IsStrict = other.IsStrict;
			}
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
			case 8u:
				TargetEntityId = input.ReadInt32();
				break;
			case 16u:
				SplineEntityId = input.ReadInt32();
				break;
			case 24u:
				IsStrict = input.ReadBool();
				break;
			}
		}
	}
}
