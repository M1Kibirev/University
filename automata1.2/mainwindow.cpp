#include "mainwindow.h"
#include "./ui_mainwindow.h"

#include <QMainWindow>
#include <QMouseEvent>

#include <thread>

MainWindow::MainWindow(QWidget *parent)
    : QMainWindow(parent)
    , ui(new Ui::MainWindow)
{
    //qDebug() << "MainWindow.MainWindow!";

    setWindowIcon(QIcon("C:/Projects/1. AutomataTheory/automata1.2/carrot.ico"));

    ui->setupUi(this);
    ui->gameWidget->setMouseTracking(true);

    QPoint homePos = QPoint(ui->gameWidget->width() / 2, ui->gameWidget->height() / 2);
    //qDebug() << "ui->gameWidget->width() = " << ui->gameWidget->width();
    //qDebug() << "ui->gameWidget->height() = " << ui->gameWidget->height();
    QPoint maxPos = QPoint(ui->gameWidget->width(), ui->gameWidget->height());

    projector = new Projector(ui->gameWidget);

    game = new Game(homePos, maxPos, projector);

    connect(game->gameVisualizator, &Visualizator::PrintToWindow, projector, &Projector::onPrintToWindow);

    CursorMovement();

    game->Start();
}

MainWindow::~MainWindow()
{
    delete ui;
}

void MainWindow::CursorMovement() {
    //qDebug() << "MainWindow.CursorMovement!";
    std::thread cursorMovementThread = std::thread([this]() {
        QPoint mousePos;
        while (true) {
            mousePos = ui->gameWidget->mapFromGlobal(QCursor::pos());
            game->cursorMoved(mousePos);
            std::this_thread::sleep_for(std::chrono::milliseconds(50));
        }
    });

    cursorMovementThread.detach();
}

void MainWindow::mousePressEvent(QMouseEvent *event) {
    //qDebug() << "MainWindow.mousePressEvent!";
    auto buttonClicked = event->buttons();

    if (buttonClicked == Qt::LeftButton) {
        game->leftButtonClicked();
    }
}
