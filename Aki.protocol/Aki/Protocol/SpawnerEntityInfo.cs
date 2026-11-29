using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SpawnerEntityInfo : IMessage<SpawnerEntityInfo>, IMessage, IEquatable<SpawnerEntityInfo>, IDeepCloneable<SpawnerEntityInfo>, IBufferMessage
{
	public enum SpawnerSubTypeOneofCase
	{
		None = 0,
		MatrixInfo = 3
	}

	private static readonly MessageParser<SpawnerEntityInfo> _parser = new MessageParser<SpawnerEntityInfo>((Func<SpawnerEntityInfo>)(() => new SpawnerEntityInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 1;

	private long incId_;

	public const int GroupTypesFieldNumber = 2;

	private GroupTypesWrapper groupTypes_;

	public const int MatrixInfoFieldNumber = 3;

	private object spawnerSubType_;

	private SpawnerSubTypeOneofCase spawnerSubTypeCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SpawnerEntityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GroupTypesWrapper GroupTypes
	{
		get
		{
			return groupTypes_;
		}
		set
		{
			groupTypes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatrixInfo MatrixInfo
	{
		get
		{
			if (spawnerSubTypeCase_ != SpawnerSubTypeOneofCase.MatrixInfo)
			{
				return null;
			}
			return (MatrixInfo)spawnerSubType_;
		}
		set
		{
			spawnerSubType_ = value;
			spawnerSubTypeCase_ = ((value != null) ? SpawnerSubTypeOneofCase.MatrixInfo : SpawnerSubTypeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpawnerSubTypeOneofCase SpawnerSubTypeCase => spawnerSubTypeCase_;

	public static SpawnerEntityInfo Create()
	{
		return new SpawnerEntityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpawnerEntityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpawnerEntityInfo(SpawnerEntityInfo other)
		: this()
	{
		incId_ = other.incId_;
		groupTypes_ = ((other.groupTypes_ != null) ? other.groupTypes_.Clone() : null);
		if (other.SpawnerSubTypeCase == SpawnerSubTypeOneofCase.MatrixInfo)
		{
			MatrixInfo = other.MatrixInfo.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpawnerEntityInfo Clone()
	{
		return new SpawnerEntityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSpawnerSubType()
	{
		spawnerSubTypeCase_ = SpawnerSubTypeOneofCase.None;
		spawnerSubType_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SpawnerEntityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SpawnerEntityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (!object.Equals(GroupTypes, other.GroupTypes))
		{
			return false;
		}
		if (!object.Equals(MatrixInfo, other.MatrixInfo))
		{
			return false;
		}
		if (SpawnerSubTypeCase != other.SpawnerSubTypeCase)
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
		if (IncId != 0L)
		{
			num ^= IncId.GetHashCode();
		}
		if (groupTypes_ != null)
		{
			num ^= GroupTypes.GetHashCode();
		}
		if (spawnerSubTypeCase_ == SpawnerSubTypeOneofCase.MatrixInfo)
		{
			num ^= MatrixInfo.GetHashCode();
		}
		num ^= (int)spawnerSubTypeCase_;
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
		if (IncId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(IncId);
		}
		if (groupTypes_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)GroupTypes);
		}
		if (spawnerSubTypeCase_ == SpawnerSubTypeOneofCase.MatrixInfo)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)MatrixInfo);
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
		if (IncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IncId);
		}
		if (groupTypes_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GroupTypes);
		}
		if (spawnerSubTypeCase_ == SpawnerSubTypeOneofCase.MatrixInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MatrixInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SpawnerEntityInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IncId != 0L)
		{
			IncId = other.IncId;
		}
		if (other.groupTypes_ != null)
		{
			if (groupTypes_ == null)
			{
				GroupTypes = new GroupTypesWrapper();
			}
			GroupTypes.MergeFrom(other.GroupTypes);
		}
		if (other.SpawnerSubTypeCase == SpawnerSubTypeOneofCase.MatrixInfo)
		{
			if (MatrixInfo == null)
			{
				MatrixInfo = new MatrixInfo();
			}
			MatrixInfo.MergeFrom(other.MatrixInfo);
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
				IncId = input.ReadInt64();
				break;
			case 18u:
				if (groupTypes_ == null)
				{
					GroupTypes = new GroupTypesWrapper();
				}
				input.ReadMessage((IMessage)(object)GroupTypes);
				break;
			case 26u:
			{
				MatrixInfo matrixInfo = new MatrixInfo();
				if (spawnerSubTypeCase_ == SpawnerSubTypeOneofCase.MatrixInfo)
				{
					matrixInfo.MergeFrom(MatrixInfo);
				}
				input.ReadMessage((IMessage)(object)matrixInfo);
				MatrixInfo = matrixInfo;
				break;
			}
			}
		}
	}
}
