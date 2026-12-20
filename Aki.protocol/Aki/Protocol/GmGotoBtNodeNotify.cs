using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GmGotoBtNodeNotify)]
public sealed class GmGotoBtNodeNotify : IMessage<GmGotoBtNodeNotify>, IMessage, IEquatable<GmGotoBtNodeNotify>, IDeepCloneable<GmGotoBtNodeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 13;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 2;

	private long treeIncId_;

	public const int TreeTypeFieldNumber = 15;

	private BtType treeType_;

	public const int TreeIdFieldNumber = 3;

	private int treeId_;

	public const int NodeIdFieldNumber = 11;

	private int nodeId_;

	public const int DungeonIdFieldNumber = 6;

	private int dungeonId_;

	public const int PositionFieldNumber = 4;

	private Vector position_;

	public const int RotationFieldNumber = 9;

	private Rotator rotation_;

	public const int ScenesFieldNumber = 7;

	private static readonly FieldCodec<GmBtSceneState> _repeated_scenes_codec = FieldCodec.ForMessage<GmBtSceneState>(58u, GmBtSceneState.Parser);

	private readonly RepeatedField<GmBtSceneState> scenes_ = new RepeatedField<GmBtSceneState>();

	public const int ErrorCodeFieldNumber = 8;

	private ErrorCode errorCode_;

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
	public BtType TreeType
	{
		get
		{
			return treeType_;
		}
		set
		{
			treeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TreeId
	{
		get
		{
			return treeId_;
		}
		set
		{
			treeId_ = value;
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
	public int DungeonId
	{
		get
		{
			return dungeonId_;
		}
		set
		{
			dungeonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Position
	{
		get
		{
			return position_;
		}
		set
		{
			position_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GmBtSceneState> Scenes => scenes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	public static GmGotoBtNodeNotify Create()
	{
		return new GmGotoBtNodeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmGotoBtNodeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmGotoBtNodeNotify(GmGotoBtNodeNotify other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		treeType_ = other.treeType_;
		treeId_ = other.treeId_;
		nodeId_ = other.nodeId_;
		dungeonId_ = other.dungeonId_;
		position_ = ((other.position_ != null) ? other.position_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		scenes_ = other.scenes_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmGotoBtNodeNotify Clone()
	{
		return new GmGotoBtNodeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GmGotoBtNodeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GmGotoBtNodeNotify other)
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
		if (TreeType != other.TreeType)
		{
			return false;
		}
		if (TreeId != other.TreeId)
		{
			return false;
		}
		if (NodeId != other.NodeId)
		{
			return false;
		}
		if (DungeonId != other.DungeonId)
		{
			return false;
		}
		if (!object.Equals(Position, other.Position))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (!scenes_.Equals(other.scenes_))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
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
		if (TreeType != BtType.Invalid)
		{
			num ^= TreeType.GetHashCode();
		}
		if (TreeId != 0)
		{
			num ^= TreeId.GetHashCode();
		}
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		if (DungeonId != 0)
		{
			num ^= DungeonId.GetHashCode();
		}
		if (position_ != null)
		{
			num ^= Position.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		num ^= ((object)scenes_).GetHashCode();
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (TreeId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TreeId);
		}
		if (position_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Position);
		}
		if (DungeonId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(DungeonId);
		}
		scenes_.WriteTo(ref output, _repeated_scenes_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)ErrorCode);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (NodeId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(NodeId);
		}
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TreeOwnerId);
		}
		if (TreeType != BtType.Invalid)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)TreeType);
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
		if (TreeType != BtType.Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TreeType);
		}
		if (TreeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreeId);
		}
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		if (DungeonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DungeonId);
		}
		if (position_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Position);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		num += scenes_.CalculateSize(_repeated_scenes_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GmGotoBtNodeNotify other)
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
		if (other.TreeType != BtType.Invalid)
		{
			TreeType = other.TreeType;
		}
		if (other.TreeId != 0)
		{
			TreeId = other.TreeId;
		}
		if (other.NodeId != 0)
		{
			NodeId = other.NodeId;
		}
		if (other.DungeonId != 0)
		{
			DungeonId = other.DungeonId;
		}
		if (other.position_ != null)
		{
			if (position_ == null)
			{
				Position = new Vector();
			}
			Position.MergeFrom(other.Position);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Rotator();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		scenes_.Add((IEnumerable<GmBtSceneState>)other.scenes_);
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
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
			case 24u:
				TreeId = input.ReadInt32();
				break;
			case 34u:
				if (position_ == null)
				{
					Position = new Vector();
				}
				input.ReadMessage((IMessage)(object)Position);
				break;
			case 48u:
				DungeonId = input.ReadInt32();
				break;
			case 58u:
				scenes_.AddEntriesFrom(ref input, _repeated_scenes_codec);
				break;
			case 64u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 74u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 88u:
				NodeId = input.ReadInt32();
				break;
			case 104u:
				TreeOwnerId = input.ReadInt32();
				break;
			case 120u:
				TreeType = (BtType)input.ReadEnum();
				break;
			}
		}
	}
}
