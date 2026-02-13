using NHT;
using UnityEngine;
using UnityEngine.AI;

public class FollowPlayerState : IState
{
    private BotInstance _botInstance;
    private AICharacterInputs _currentInputs;
    private Vector3 _targetPosition;
    private bool _hasValidPath;

    public FollowPlayerState(BotInstance botInstance)
    {
        _botInstance = botInstance;
    }

    public void Enter()
    {
        Debug.Log("Bot entering Follow Player state");
        _hasValidPath = false;
        _targetPosition = _botInstance.transform.position;
    }

    public void Execute()
    {
        if (_botInstance.PlayerTransform == null || _botInstance.CharacterController == null)
            return;

        // Calculate distance to player
        Vector3 playerPosition = _botInstance.PlayerTransform.position;
        Vector3 botPosition = _botInstance.transform.position;
        float distanceToPlayer = Vector3.Distance(botPosition, playerPosition);

        // Update path periodically or when player moves significantly
        if (_botInstance.ShouldUpdatePath() || Vector3.Distance(_targetPosition, playerPosition) > 1f)
        {
            UpdatePath(playerPosition, distanceToPlayer);
        }

        // Calculate movement inputs
        CalculateMovementInputs(distanceToPlayer);
        
        // Apply inputs to character controller
        _botInstance.CharacterController.SetInputs(ref _currentInputs);
    }

    public void Exit()
    {
        Debug.Log("Bot exiting Follow Player state");
        
        // Stop movement
        _currentInputs.MoveVector = Vector3.zero;
        _currentInputs.LookVector = _botInstance.transform.forward;
        _botInstance.CharacterController.SetInputs(ref _currentInputs);
    }

    private void UpdatePath(Vector3 playerPosition, float distanceToPlayer)
    {
        NavMeshAgent agent = _botInstance.NavMeshAgent;
        
        if (agent == null) return;

        // Only calculate new path if bot is too far from player
        if (distanceToPlayer > _botInstance.FollowDistance)
        {
            // Calculate a position near the player but not too close
            Vector3 directionToBot = (_botInstance.transform.position - playerPosition).normalized;
            Vector3 desiredPosition = playerPosition + directionToBot * _botInstance.StopDistance;
            
            // Try to find a valid position on navmesh
            NavMeshHit hit;
            if (NavMesh.SamplePosition(desiredPosition, out hit, 5f, NavMesh.AllAreas))
            {
                desiredPosition = hit.position;
            }
            
            // Set destination
            _hasValidPath = agent.SetDestination(desiredPosition);
            _targetPosition = playerPosition;
        }
        else
        {
            // Player is close enough, stop pathfinding
            _hasValidPath = false;
            if (agent.hasPath)
            {
                agent.ResetPath();
            }
        }
    }

    private void CalculateMovementInputs(float distanceToPlayer)
    {
        NavMeshAgent agent = _botInstance.NavMeshAgent;
        Vector3 botPosition = _botInstance.transform.position;
        Vector3 playerPosition = _botInstance.PlayerTransform.position;

        // Initialize inputs
        _currentInputs.MoveVector = Vector3.zero;
        _currentInputs.LookVector = _botInstance.transform.forward;
        if (_botInstance.CharacterController.CurrentCharacterState == CharacterState.Climbing)
        {
            float botHeight = botPosition.y;
            float targetHeight = playerPosition.y;
            
            // Compare heights to decide climb direction
            if (targetHeight > botHeight)
            {
                // Player is higher - climb up
                _currentInputs.MoveVector = Vector3.forward;
                Debug.Log("Bot climbing UP - player is higher");
            }
            else if (targetHeight < botHeight - 0.5f) // Small threshold to avoid jittering
            {
                // Player is significantly lower - climb down
                _currentInputs.MoveVector = Vector3.back;
                Debug.Log("Bot climbing DOWN - player is lower");
            }
            else
            {
                // Heights are similar - stop climbing
                _currentInputs.MoveVector = Vector3.zero;
                Debug.Log("Bot stopping on ladder - heights are similar");
            }
            
            _currentInputs.LookVector = _botInstance.transform.forward;
            return;
        }

        // If player is too close, don't move
        if (distanceToPlayer < _botInstance.StopDistance)
        {
            // Just look at player
            Vector3 lookDirection = (playerPosition - botPosition).normalized;
            lookDirection.y = 0; // Keep look direction horizontal
            if (lookDirection.sqrMagnitude > 0.01f)
            {
                _currentInputs.LookVector = lookDirection;
            }
            return;
        }

        // If we have a valid path and agent is on navmesh
        if (_hasValidPath && agent.hasPath && agent.remainingDistance > 0.1f)
        {
            Vector3 nextWaypoint;
            
            // Get next waypoint from NavMesh path
            if (agent.path.corners.Length > 1)
            {
                nextWaypoint = agent.path.corners[1]; // Next corner after current position
            }
            else
            {
                nextWaypoint = agent.destination;
            }

            // Calculate movement direction
            Vector3 moveDirection = (nextWaypoint - botPosition).normalized;
            moveDirection.y = 0; // Keep movement horizontal for character controller

            if (moveDirection.sqrMagnitude > 0.01f)
            {
                _currentInputs.MoveVector = moveDirection;
                _currentInputs.LookVector = moveDirection;
            }
        }
        else if (distanceToPlayer > _botInstance.FollowDistance)
        {
            // Fallback: move directly towards player if no valid path
            Vector3 directDirection = (playerPosition - botPosition).normalized;
            directDirection.y = 0;
            
            if (directDirection.sqrMagnitude > 0.01f)
            {
                _currentInputs.MoveVector = directDirection;
                _currentInputs.LookVector = directDirection;
            }
        }
    }
}