using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FastReturnDungeonRequest)]
public sealed class FastReturnDungeonRequest : IMessage<FastReturnDungeonRequest>, IMessage, IEquatable<FastReturnDungeonRequest>, IDeepCloneable<FastReturnDungeonRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 15;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 14;

	private long treeIncId_;

	public const int NodeIdFieldNumber = 10;

	private int nodeId_;

	public const int RoleIdsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	public const int ContinueInstFieldNumber = 6;

	private bool continueInst_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TreeOwnerId
	{
		get
		{
			return treeOwnerId_;
		}
		set
		{
			treeOwnerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TreeIncId
	{
		get
		{
			return treeIncId_;
		}
		set
		{
			treeIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NodeId
	{
		get
		{
			return nodeId_;
		}
		set
		{
			nodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleIds => roleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ContinueInst
	{
		get
		{
			return continueInst_;
		}
		set
		{
			continueInst_ = value;
		}
	}

	public static FastReturnDungeonRequest Create()
	{
		return new FastReturnDungeonRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FastReturnDungeonRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FastReturnDungeonRequest(FastReturnDungeonRequest other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		nodeId_ = other.nodeId_;
		roleIds_ = other.roleIds_.Clone();
		continueInst_ = other.continueInst_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FastReturnDungeonRequest Clone()
	{
		return new FastReturnDungeonRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FastReturnDungeonRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FastReturnDungeonRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreeOwnerId != other.TreeOwnerId)
		{
			return false;
		}
		if (TreeIncId != other.TreeIncId)
		{
			return false;
		}
		if (NodeId != other.NodeId)
		{
			return false;
		}
		if (!roleIds_.Equals(other.roleIds_))
		{
			return false;
		}
		if (ContinueInst != other.ContinueInst)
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
		if (TreeOwnerId != 0)
		{
			num ^= TreeOwnerId.GetHashCode();
		}
		if (TreeIncId != 0L)
		{
			num ^= TreeIncId.GetHashCode();
		}
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		num ^= ((object)roleIds_).GetHashCode();
		if (ContinueInst)
		{
			num ^= ContinueInst.GetHashCode();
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
		if (ContinueInst)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(ContinueInst);
		}
		if (NodeId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(NodeId);
		}
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(TreeIncId);
		}
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(TreeOwnerId);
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
		if (TreeOwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreeOwnerId);
		}
		if (TreeIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TreeIncId);
		}
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		if (ContinueInst)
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
	public void MergeFrom(FastReturnDungeonRequest other)
	{
		if (other != null)
		{
			if (other.TreeOwnerId != 0)
			{
				TreeOwnerId = other.TreeOwnerId;
			}
			if (other.TreeIncId != 0L)
			{
				TreeIncId = other.TreeIncId;
			}
			if (other.NodeId != 0)
			{
				NodeId = other.NodeId;
			}
			roleIds_.Add((IEnumerable<int>)other.roleIds_);
			if (other.ContinueInst)
			{
				ContinueInst = other.ContinueInst;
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
			case 48u:
				ContinueInst = input.ReadBool();
				break;
			case 80u:
				NodeId = input.ReadInt32();
				break;
			case 96u:
			case 98u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			case 112u:
				TreeIncId = input.ReadInt64();
				break;
			case 120u:
				TreeOwnerId = input.ReadInt32();
				break;
			}
		}
	}
}
