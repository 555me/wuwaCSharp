using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AreaSealInfo : IMessage<AreaSealInfo>, IMessage, IEquatable<AreaSealInfo>, IDeepCloneable<AreaSealInfo>, IBufferMessage
{
	private static readonly MessageParser<AreaSealInfo> _parser = new MessageParser<AreaSealInfo>((Func<AreaSealInfo>)(() => new AreaSealInfo()));

	private UnknownFieldSet _unknownFields;

	public const int UIdFieldNumber = 1;

	private int uId_;

	public const int AreaTypeFieldNumber = 2;

	private BattleAreaType areaType_;

	public const int IsSealFieldNumber = 3;

	private bool isSeal_;

	public const int UnLockRoundFieldNumber = 4;

	private int unLockRound_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AreaSealInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UId
	{
		get
		{
			return uId_;
		}
		set
		{
			uId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleAreaType AreaType
	{
		get
		{
			return areaType_;
		}
		set
		{
			areaType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSeal
	{
		get
		{
			return isSeal_;
		}
		set
		{
			isSeal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnLockRound
	{
		get
		{
			return unLockRound_;
		}
		set
		{
			unLockRound_ = value;
		}
	}

	public static AreaSealInfo Create()
	{
		return new AreaSealInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaSealInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaSealInfo(AreaSealInfo other)
		: this()
	{
		uId_ = other.uId_;
		areaType_ = other.areaType_;
		isSeal_ = other.isSeal_;
		unLockRound_ = other.unLockRound_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaSealInfo Clone()
	{
		return new AreaSealInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AreaSealInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AreaSealInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UId != other.UId)
		{
			return false;
		}
		if (AreaType != other.AreaType)
		{
			return false;
		}
		if (IsSeal != other.IsSeal)
		{
			return false;
		}
		if (UnLockRound != other.UnLockRound)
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
		if (UId != 0)
		{
			num ^= UId.GetHashCode();
		}
		if (AreaType != BattleAreaType.Retrieve)
		{
			num ^= AreaType.GetHashCode();
		}
		if (IsSeal)
		{
			num ^= IsSeal.GetHashCode();
		}
		if (UnLockRound != 0)
		{
			num ^= UnLockRound.GetHashCode();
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
		if (UId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(UId);
		}
		if (AreaType != BattleAreaType.Retrieve)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)AreaType);
		}
		if (IsSeal)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsSeal);
		}
		if (UnLockRound != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(UnLockRound);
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
		if (UId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UId);
		}
		if (AreaType != BattleAreaType.Retrieve)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AreaType);
		}
		if (IsSeal)
		{
			num += 2;
		}
		if (UnLockRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockRound);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AreaSealInfo other)
	{
		if (other != null)
		{
			if (other.UId != 0)
			{
				UId = other.UId;
			}
			if (other.AreaType != BattleAreaType.Retrieve)
			{
				AreaType = other.AreaType;
			}
			if (other.IsSeal)
			{
				IsSeal = other.IsSeal;
			}
			if (other.UnLockRound != 0)
			{
				UnLockRound = other.UnLockRound;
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
				UId = input.ReadInt32();
				break;
			case 16u:
				AreaType = (BattleAreaType)input.ReadEnum();
				break;
			case 24u:
				IsSeal = input.ReadBool();
				break;
			case 32u:
				UnLockRound = input.ReadInt32();
				break;
			}
		}
	}
}
