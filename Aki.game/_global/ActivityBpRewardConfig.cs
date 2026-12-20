using System.Collections.Generic;

public sealed record ActivityBpRewardConfig(int Id, int BpExpItemId, int BpGroup, IReadOnlyList<int> PreviewLimitRewardIds, IReadOnlyList<string> LimitPreviewPicList, IReadOnlyList<int> PreviewRewardIds, IReadOnlyList<string> PreviewPicList, IReadOnlyList<int> TaskGroupIds, IReadOnlyList<ActivityBpLevelConfig> BpLevels, IReadOnlyList<ActivityBpTaskGroupConfig> TaskGroups, IReadOnlyList<ActivityBpTaskConfig> Tasks);
