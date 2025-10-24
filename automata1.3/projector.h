#ifndef PROJECTOR_H
#define PROJECTOR_H

#include <QMainWindow>
#include <QObject>
#include <QWidget>
#include <QLabel>

class Projector : public QObject
{
    Q_OBJECT

public:
    QLabel* gameWindow;

    Projector(QLabel* window):
        gameWindow(window) {}

    void onPrintToWindow(QPixmap pixmap) {
        //qDebug() << "Projector.onPrintToWindow!";
        QMetaObject::invokeMethod(gameWindow, "setPixmap", Qt::QueuedConnection, Q_ARG(QPixmap, pixmap));
        gameWindow->update();
    }
};

#endif // PROJECTOR_H
