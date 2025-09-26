using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Line : MonoBehaviour
{
    private LineRenderer _renedere;
    private EdgeCollider2D _collider;
    private List<Vector2> _positions;
    private void Awake()
    {
        _renedere = GetComponent<LineRenderer>();
        _collider = GetComponent<EdgeCollider2D>();
        _positions = new List<Vector2>();
    }

    public void AddPosition(Vector2 position)
    {
        if (_positions.LastOrDefault() == position) return;

        _positions.Add(position);
        UpdateLine();
    }

    private void UpdateLine()
    {
        UpdateRenerer();
        UpdateCollider();
    }

    private void UpdateCollider()
    {
        if (_positions.Count > 1)
        {
            _collider.SetPoints(_positions);
        }
    }

    private void UpdateRenerer()
    {
        _renedere.positionCount = _positions.Count;
        _renedere.SetPosition(_positions.Count - 1, _positions.Last());
    }
}
