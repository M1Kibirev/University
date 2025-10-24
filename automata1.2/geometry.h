#ifndef GEOMETRY_H
#define GEOMETRY_H

#include <QPoint>
#include <QMainWindow>

static double distance(const QPoint& p1, const QPoint& p2) {
    //qDebug() << "Geometry.distance!";
    int dx = p2.x() - p1.x();
    int dy = p2.y() - p1.y();
    return std::sqrt(dx * dx + dy * dy);
}

#endif // GEOMETRY_H
