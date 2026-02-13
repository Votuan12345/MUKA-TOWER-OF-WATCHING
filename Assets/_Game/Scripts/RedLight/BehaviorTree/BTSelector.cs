using System.Collections.Generic;

/// <summary>
/// Selector: Chạy từng child theo thứ tự. Nếu một child trả về Success → dừng và trả Success.
/// Nếu một child trả về Running → dừng và trả Running. 
/// Nếu tất cả child trả về Failure → Selector trả Failure.
/// </summary>
public class BTSelector : BTNode
{
    private readonly List<BTNode> _children;
    private int _currentIndex = 0;

    public BTSelector(params BTNode[] children)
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
            if (status == BTStatus.Success)
            {
                _currentIndex = 0;
                return BTStatus.Success;
            }
            // status == Failure → chuyển qua child tiếp
            _currentIndex++;
        }
        // tất cả children trả về Failure
        _currentIndex = 0;
        return BTStatus.Failure;
    }
}