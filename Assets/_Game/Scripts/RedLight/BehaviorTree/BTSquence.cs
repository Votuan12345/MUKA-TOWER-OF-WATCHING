using System.Collections.Generic;

/// <summary>
/// Sequence: Chạy từng child theo thứ tự. Nếu một child trả về Failure → dừng và trả Failure. 
/// Nếu tất cả child trả về Success → Sequence trả về Success. 
/// Nếu một child trả về Running → Sequence trả về Running (và ghi nhớ chạy đến child đó). 
/// </summary>
public class BTSequence : BTNode
{
    private readonly List<BTNode> _children;
    private int _currentIndex = 0;

    public BTSequence(params BTNode[] children)
    {
        _children = new List<BTNode>(children);
    }

    public override BTStatus Tick(BotContext context)
    {
        while (_currentIndex < _children.Count)
        {
            BTStatus status = _children[_currentIndex].Tick(context);
            if (status == BTStatus.Running)
                return BTStatus.Running;
            if (status == BTStatus.Failure)
            {
                _currentIndex = 0;
                return BTStatus.Failure;
            }
            // status == Success → chuyển qua child tiếp
            _currentIndex++;
        }
        // tất cả con trả về Success
        _currentIndex = 0;
        return BTStatus.Success;
    }
}