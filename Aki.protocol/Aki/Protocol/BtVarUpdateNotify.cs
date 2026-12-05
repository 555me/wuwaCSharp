using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BtVarUpdateNotify)]
public sealed class BtVarUpdateNotify : IMessage<BtVarUpdateNotify>, IMessage, IEquatable<BtVarUpdateNotify>, IDeepCloneable<BtVarUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 14;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 2;

	private long treeIncId_;

	public const int VarNameFieldNumber = 5;

	private string varName_ = "";

	public const int VarDefineFieldNumber = 7;

	private VarDefinePb varDefine_;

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
	public string VarName
	{
		get
		{
			return varName_;
		}
		set
		{
			varName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VarDefinePb VarDefine
	{
		get
		{
			return varDefine_;
		}
		set
		{
			varDefine_ = value;
		}
	}

	public static BtVarUpdateNotify Create()
	{
		return new BtVarUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtVarUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtVarUpdateNotify(BtVarUpdateNotify other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		varName_ = other.varName_;
		varDefine_ = ((other.varDefine_ != null) ? other.varDefine_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtVarUpdateNotify Clone()
	{
		return new BtVarUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BtVarUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BtVarUpdateNotify other)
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
		if (VarName != other.VarName)
		{
			return false;
		}
		if (!object.Equals(VarDefine, other.VarDefine))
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
		if (VarName.Length != 0)
		{
			num ^= VarName.GetHashCode();
		}
		if (varDefine_ != null)
		{
			num ^= VarDefine.GetHashCode();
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
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(TreeIncId);
		}
		if (VarName.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(VarName);
		}
		if (varDefine_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)VarDefine);
		}
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)112);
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
		if (VarName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(VarName);
		}
		if (varDefine_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VarDefine);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BtVarUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TreeOwnerId != 0)
		{
			TreeOwnerId = other.TreeOwnerId;
		}
		if (other.TreeIncId != 0L)
		{
			TreeIncId = other.TreeIncId;
		}
		if (other.VarName.Length != 0)
		{
			VarName = other.VarName;
		}
		if (other.varDefine_ != null)
		{
			if (varDefine_ == null)
			{
				VarDefine = new VarDefinePb();
			}
			VarDefine.MergeFrom(other.VarDefine);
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
			case 16u:
				TreeIncId = input.ReadInt64();
				break;
			case 42u:
				VarName = input.ReadString();
				break;
			case 58u:
				if (varDefine_ == null)
				{
					VarDefine = new VarDefinePb();
				}
				input.ReadMessage((IMessage)(object)VarDefine);
				break;
			case 112u:
				TreeOwnerId = input.ReadInt32();
				break;
			}
		}
	}
}
