using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TreeInfo : IMessage<TreeInfo>, IMessage, IEquatable<TreeInfo>, IDeepCloneable<TreeInfo>, IBufferMessage
{
	private static readonly MessageParser<TreeInfo> _parser = new MessageParser<TreeInfo>((Func<TreeInfo>)(() => new TreeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 1;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 2;

	private long treeIncId_;

	public const int BtTypeFieldNumber = 3;

	private BtType btType_;

	public const int BlackboardIdFieldNumber = 4;

	private int blackboardId_;

	public const int NodesFieldNumber = 5;

	private static readonly Codec<int, NodeInfo> _map_nodes_codec = new Codec<int, NodeInfo>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<NodeInfo>(18u, NodeInfo.Parser), 42u);

	private readonly MapField<int, NodeInfo> nodes_ = new MapField<int, NodeInfo>();

	public const int VarsFieldNumber = 6;

	private static readonly Codec<string, VarDefinePb> _map_vars_codec = new Codec<string, VarDefinePb>(FieldCodec.ForString(10u, ""), FieldCodec.ForMessage<VarDefinePb>(18u, VarDefinePb.Parser), 50u);

	private readonly MapField<string, VarDefinePb> vars_ = new MapField<string, VarDefinePb>();

	public const int TimerInfosFieldNumber = 7;

	private static readonly FieldCodec<TimerInfoPb> _repeated_timerInfos_codec = FieldCodec.ForMessage<TimerInfoPb>(58u, TimerInfoPb.Parser);

	private readonly RepeatedField<TimerInfoPb> timerInfos_ = new RepeatedField<TimerInfoPb>();

	public const int SuspendTypeFieldNumber = 8;

	private int suspendType_;

	public const int OccupationInfoFieldNumber = 9;

	private static readonly FieldCodec<OccupationPbInfo> _repeated_occupationInfo_codec = FieldCodec.ForMessage<OccupationPbInfo>(74u, OccupationPbInfo.Parser);

	private readonly RepeatedField<OccupationPbInfo> occupationInfo_ = new RepeatedField<OccupationPbInfo>();

	public const int AudioStatesFieldNumber = 10;

	private static readonly Codec<string, string> _map_audioStates_codec = new Codec<string, string>(FieldCodec.ForString(10u, ""), FieldCodec.ForString(18u, ""), 82u);

	private readonly MapField<string, string> audioStates_ = new MapField<string, string>();

	public const int IsScreenOccupyFieldNumber = 11;

	private bool isScreenOccupy_;

	public const int CharacterLookAtInfosFieldNumber = 12;

	private static readonly FieldCodec<CharacterLookAtInfo> _repeated_characterLookAtInfos_codec = FieldCodec.ForMessage<CharacterLookAtInfo>(98u, CharacterLookAtInfo.Parser);

	private readonly RepeatedField<CharacterLookAtInfo> characterLookAtInfos_ = new RepeatedField<CharacterLookAtInfo>();

	public const int SuspendNodeIdFieldNumber = 13;

	private int suspendNodeId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TreeInfo> Parser => _parser;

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
	public BtType BtType
	{
		get
		{
			return btType_;
		}
		set
		{
			btType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BlackboardId
	{
		get
		{
			return blackboardId_;
		}
		set
		{
			blackboardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, NodeInfo> Nodes => nodes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, VarDefinePb> Vars => vars_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TimerInfoPb> TimerInfos => timerInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuspendType
	{
		get
		{
			return suspendType_;
		}
		set
		{
			suspendType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OccupationPbInfo> OccupationInfo => occupationInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, string> AudioStates => audioStates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsScreenOccupy
	{
		get
		{
			return isScreenOccupy_;
		}
		set
		{
			isScreenOccupy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CharacterLookAtInfo> CharacterLookAtInfos => characterLookAtInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuspendNodeId
	{
		get
		{
			return suspendNodeId_;
		}
		set
		{
			suspendNodeId_ = value;
		}
	}

	public static TreeInfo Create()
	{
		return new TreeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreeInfo(TreeInfo other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		btType_ = other.btType_;
		blackboardId_ = other.blackboardId_;
		nodes_ = other.nodes_.Clone();
		vars_ = other.vars_.Clone();
		timerInfos_ = other.timerInfos_.Clone();
		suspendType_ = other.suspendType_;
		occupationInfo_ = other.occupationInfo_.Clone();
		audioStates_ = other.audioStates_.Clone();
		isScreenOccupy_ = other.isScreenOccupy_;
		characterLookAtInfos_ = other.characterLookAtInfos_.Clone();
		suspendNodeId_ = other.suspendNodeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreeInfo Clone()
	{
		return new TreeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TreeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TreeInfo other)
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
		if (BtType != other.BtType)
		{
			return false;
		}
		if (BlackboardId != other.BlackboardId)
		{
			return false;
		}
		if (!Nodes.Equals(other.Nodes))
		{
			return false;
		}
		if (!Vars.Equals(other.Vars))
		{
			return false;
		}
		if (!timerInfos_.Equals(other.timerInfos_))
		{
			return false;
		}
		if (SuspendType != other.SuspendType)
		{
			return false;
		}
		if (!occupationInfo_.Equals(other.occupationInfo_))
		{
			return false;
		}
		if (!AudioStates.Equals(other.AudioStates))
		{
			return false;
		}
		if (IsScreenOccupy != other.IsScreenOccupy)
		{
			return false;
		}
		if (!characterLookAtInfos_.Equals(other.characterLookAtInfos_))
		{
			return false;
		}
		if (SuspendNodeId != other.SuspendNodeId)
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
		if (BtType != BtType.Invalid)
		{
			num ^= BtType.GetHashCode();
		}
		if (BlackboardId != 0)
		{
			num ^= BlackboardId.GetHashCode();
		}
		num ^= ((object)Nodes).GetHashCode();
		num ^= ((object)Vars).GetHashCode();
		num ^= ((object)timerInfos_).GetHashCode();
		if (SuspendType != 0)
		{
			num ^= SuspendType.GetHashCode();
		}
		num ^= ((object)occupationInfo_).GetHashCode();
		num ^= ((object)AudioStates).GetHashCode();
		if (IsScreenOccupy)
		{
			num ^= IsScreenOccupy.GetHashCode();
		}
		num ^= ((object)characterLookAtInfos_).GetHashCode();
		if (SuspendNodeId != 0)
		{
			num ^= SuspendNodeId.GetHashCode();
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
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TreeOwnerId);
		}
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(TreeIncId);
		}
		if (BtType != BtType.Invalid)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)BtType);
		}
		if (BlackboardId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BlackboardId);
		}
		nodes_.WriteTo(ref output, _map_nodes_codec);
		vars_.WriteTo(ref output, _map_vars_codec);
		timerInfos_.WriteTo(ref output, _repeated_timerInfos_codec);
		if (SuspendType != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(SuspendType);
		}
		occupationInfo_.WriteTo(ref output, _repeated_occupationInfo_codec);
		audioStates_.WriteTo(ref output, _map_audioStates_codec);
		if (IsScreenOccupy)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsScreenOccupy);
		}
		characterLookAtInfos_.WriteTo(ref output, _repeated_characterLookAtInfos_codec);
		if (SuspendNodeId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(SuspendNodeId);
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
		if (BtType != BtType.Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BtType);
		}
		if (BlackboardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BlackboardId);
		}
		num += nodes_.CalculateSize(_map_nodes_codec);
		num += vars_.CalculateSize(_map_vars_codec);
		num += timerInfos_.CalculateSize(_repeated_timerInfos_codec);
		if (SuspendType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuspendType);
		}
		num += occupationInfo_.CalculateSize(_repeated_occupationInfo_codec);
		num += audioStates_.CalculateSize(_map_audioStates_codec);
		if (IsScreenOccupy)
		{
			num += 2;
		}
		num += characterLookAtInfos_.CalculateSize(_repeated_characterLookAtInfos_codec);
		if (SuspendNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuspendNodeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TreeInfo other)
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
			if (other.BtType != BtType.Invalid)
			{
				BtType = other.BtType;
			}
			if (other.BlackboardId != 0)
			{
				BlackboardId = other.BlackboardId;
			}
			nodes_.MergeFrom((IDictionary<int, NodeInfo>)other.nodes_);
			vars_.MergeFrom((IDictionary<string, VarDefinePb>)other.vars_);
			timerInfos_.Add((IEnumerable<TimerInfoPb>)other.timerInfos_);
			if (other.SuspendType != 0)
			{
				SuspendType = other.SuspendType;
			}
			occupationInfo_.Add((IEnumerable<OccupationPbInfo>)other.occupationInfo_);
			audioStates_.MergeFrom((IDictionary<string, string>)other.audioStates_);
			if (other.IsScreenOccupy)
			{
				IsScreenOccupy = other.IsScreenOccupy;
			}
			characterLookAtInfos_.Add((IEnumerable<CharacterLookAtInfo>)other.characterLookAtInfos_);
			if (other.SuspendNodeId != 0)
			{
				SuspendNodeId = other.SuspendNodeId;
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
				TreeOwnerId = input.ReadInt32();
				break;
			case 16u:
				TreeIncId = input.ReadInt64();
				break;
			case 24u:
				BtType = (BtType)input.ReadEnum();
				break;
			case 32u:
				BlackboardId = input.ReadInt32();
				break;
			case 42u:
				nodes_.AddEntriesFrom(ref input, _map_nodes_codec);
				break;
			case 50u:
				vars_.AddEntriesFrom(ref input, _map_vars_codec);
				break;
			case 58u:
				timerInfos_.AddEntriesFrom(ref input, _repeated_timerInfos_codec);
				break;
			case 64u:
				SuspendType = input.ReadInt32();
				break;
			case 74u:
				occupationInfo_.AddEntriesFrom(ref input, _repeated_occupationInfo_codec);
				break;
			case 82u:
				audioStates_.AddEntriesFrom(ref input, _map_audioStates_codec);
				break;
			case 88u:
				IsScreenOccupy = input.ReadBool();
				break;
			case 98u:
				characterLookAtInfos_.AddEntriesFrom(ref input, _repeated_characterLookAtInfos_codec);
				break;
			case 104u:
				SuspendNodeId = input.ReadInt32();
				break;
			}
		}
	}
}
